using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TechToysDomain;

namespace TechToysRepository
{
    /// <summary>Registra na tabela Auditoria toda inclusão, edição e remoção feita pelo EF.</summary>
    public sealed class AuditoriaInterceptor : SaveChangesInterceptor
    {
        private readonly UsuarioAtualService _usuarioService;

        // Registros novos só recebem o Id verdadeiro depois do INSERT; guardamos para corrigir depois.
        private readonly List<(Auditoria Auditoria, Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry Entry)> _pendentes = new();

        public AuditoriaInterceptor(UsuarioAtualService usuarioService)
        {
            _usuarioService = usuarioService;
        }

        public override InterceptionResult<int> SavingChanges(
            DbContextEventData eventData, InterceptionResult<int> result)
        {
            PrepararAuditoria(eventData.Context);
            return result;
        }

        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
            DbContextEventData eventData,
            InterceptionResult<int> result,
            CancellationToken cancellationToken = default)
        {
            PrepararAuditoria(eventData.Context);
            return ValueTask.FromResult(result);
        }

        public override int SavedChanges(SaveChangesCompletedEventData eventData, int result)
        {
            AtualizarIdsDosNovos(eventData.Context);
            return result;
        }

        public override ValueTask<int> SavedChangesAsync(
            SaveChangesCompletedEventData eventData, int result, CancellationToken cancellationToken = default)
        {
            AtualizarIdsDosNovos(eventData.Context);
            return ValueTask.FromResult(result);
        }

        private void AtualizarIdsDosNovos(DbContext? context)
        {
            if (context == null || _pendentes.Count == 0) return;

            var pendentes = _pendentes.ToList();
            _pendentes.Clear();
            foreach (var (auditoria, entry) in pendentes)
            {
                var id = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id")?.CurrentValue;
                if (id != null) auditoria.EntidadeId = Convert.ToInt32(id);
            }
            context.SaveChanges(); // grava os Ids corrigidos (não gera nova auditoria)
        }

        private void PrepararAuditoria(DbContext? context)
        {
            if (context == null) return;

            _pendentes.Clear(); // descarta sobras de um salvamento que falhou
            context.ChangeTracker.DetectChanges();
            var usuario = _usuarioService.ObterUsuario();
            var auditorias = new List<Auditoria>();

            // Materializa antes de adicionar auditorias para não iterar sobre a própria auditoria.
            var alteracoes = context.ChangeTracker.Entries()
                .Where(entry => entry.Entity is not Auditoria &&
                                entry.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
                .ToList();

            foreach (var entry in alteracoes)
            {
                var auditoria = new Auditoria
                {
                    Entidade = entry.Metadata.ClrType.Name,
                    Usuario = usuario,
                    DataHora = DateTime.Now,
                    Operacao = entry.State switch
                    {
                        EntityState.Added => "Adicionado",
                        EntityState.Modified => "Editado",
                        EntityState.Deleted => "Removido",
                        _ => "Alterado"
                    }
                };

                var idProp = entry.Properties.FirstOrDefault(p => p.Metadata.Name == "Id");
                if (idProp?.CurrentValue != null)
                    auditoria.EntidadeId = Convert.ToInt32(idProp.CurrentValue);

                if (entry.State == EntityState.Added)
                {
                    auditoria.DadosNovos = SerializarPropriedades(entry);
                    if (idProp?.IsTemporary == true)
                        _pendentes.Add((auditoria, entry));
                }
                else if (entry.State == EntityState.Deleted)
                    auditoria.DadosAntigos = SerializarPropriedades(entry);
                else
                {
                    auditoria.DadosAntigos = SerializarPropriedades(entry, somenteAlterados: true);
                    auditoria.DadosNovos = SerializarPropriedades(entry, somenteAlterados: true);
                }

                auditorias.Add(auditoria);
            }

            if (auditorias.Count > 0)
                context.Set<Auditoria>().AddRange(auditorias);
        }

        private static string SerializarPropriedades(
            Microsoft.EntityFrameworkCore.ChangeTracking.EntityEntry entry,
            bool somenteAlterados = false)
        {
            var nomes = new List<string>();

            foreach (var propriedade in entry.Properties)
            {
                var nome = propriedade.Metadata.Name;
                if (somenteAlterados && !propriedade.IsModified) continue;

                // Registra apenas nomes de campos, nunca valores. Credenciais e campos
                // de contato são omitidos até mesmo da lista de propriedades.
                if (nome.Contains("senha", StringComparison.OrdinalIgnoreCase) ||
                    nome.Contains("password", StringComparison.OrdinalIgnoreCase) ||
                    nome.Contains("token", StringComparison.OrdinalIgnoreCase) ||
                    nome.Contains("secret", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("Email", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("Telefone", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("Endereco", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("CPF", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("CNPJ", StringComparison.OrdinalIgnoreCase) ||
                    nome.Equals("NomeFantasia", StringComparison.OrdinalIgnoreCase))
                    continue;

                nomes.Add(nome);
            }

            return JsonSerializer.Serialize(nomes);
        }
    }
}
