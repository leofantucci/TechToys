# TechToys — Infinity Soluções (Windows Forms)

Versão desktop (Windows Forms) do sistema de gestão do BlazorApp2, seguindo a mesma
estrutura do projeto **Cinema** do professor.

## Estrutura (igual ao Cinema)

| Projeto | O que tem |
|---|---|
| `TechToysDomain` | Entidades (as mesmas do BlazorApp2) herdando `Base/BaseEntity` |
| `TechToysRepository` | `Base/BaseRepository`, `Context/MyDBContext`, `Mapping/*Map` (um por entidade), auditoria e usuário logado |
| `TechToysService` | `Base/BaseService`, `Validators/*Validator` (FluentValidation) e `Services/` com as regras de estoque, vendas e usuários |
| `TechToysApp` | Windows Forms (ReaLTaiizor): `FormPrincipal`, `FormLogin`, `Base/CadastroBase`, `Cadastros/*`, `Consultas/*`, `Models/*ViewModel`, `Infra/ConfigureDI`, `Config/ConfigDB.txt` |
| `TechToysTest` | Testes MSTest (domínio, repositório e serviços) + `TechToysDB.sql` |

## Como rodar no PC da faculdade

1. **PostgreSQL** rodando em `localhost:5432` com usuário `postgres` e senha `ifsp`
   (o mesmo do professor). Se for diferente, altere `TechToysApp/Config/ConfigDB.txt`.
2. Abra `TechToys.slnx` no Visual Studio.
3. Clique com o botão direito em **TechToysApp** → *Definir como Projeto de Inicialização*.
4. Rode (F5). O banco `TechToysDB` e as tabelas são criados sozinhos na primeira vez
   (`EnsureCreated`, igual ao Cinema). Se preferir criar na mão, use `TechToysTest/TechToysDB.sql`.
5. **Primeiro acesso:** como o banco está vazio, o login e a senha digitados
   (senha com no mínimo 10 caracteres) viram o **administrador**. Depois, cadastre os
   outros usuários em *Administração → Usuários*.

## Telas

Todas as telas de cadastro abrem direto na **consulta** (grade com os registros) e têm os
botões **Novo**, **Editar** (ou duplo clique na linha) e **Excluir**. O botão Salvar/Cancelar
fica na aba de cadastro.

- **Cadastros:** Clientes, Fornecedores, Impressoras, Matérias-primas, Embalagens
- **Produção:** Peças (várias matérias-primas por peça) e Produtos (composição de peças)
- **Estoque:** saldo de todos os itens + movimentação (entrada de peça = produção, entrada de
  produto = fabricação), e o histórico de movimentações
- **Venda:** vendas com produtos e embalagens (dá baixa no estoque; excluir = cancelar e devolver ao estoque)
- **Administração** (só admin): Usuários e Auditoria

Permissões (iguais ao sistema web): **admin** e **gerente** fazem tudo nos cadastros;
**funcionário** consulta e registra vendas; usuários e auditoria são só do **admin**.

## Ver as telas no Designer

Dê duplo clique em qualquer formulário (por exemplo `Cadastros/CadastroPeca.cs`) para abrir
o **Windows Forms Designer**. Os cadastros herdam de `Base/CadastroBase` (igual ao
Cinema). Por isso o Designer mostra as abas Consulta/Cadastro e os botões da base, e os
campos de cada tela ficam na aba **Cadastro**.

> Se o Designer reclamar na primeira vez, compile a solução (Ctrl+Shift+B) e abra de novo.

## Testes

Os testes de banco usam bancos separados (`TechToysTestDB` e `TechToysTestRepositoryDB`) para
não misturar com os dados do sistema. Rode pelo *Gerenciador de Testes* do Visual Studio ou
com `dotnet test`.
