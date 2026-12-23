namespace GestaoOscAPI.Swagger
{
    /// <summary>JSONs de exemplo usados na documentação. Os dados são fictícios.</summary>
    public static class Exemplos
    {
        // ---------- Erros ----------

        public const string NaoAutorizado = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.2",
              "title": "Unauthorized",
              "status": 401,
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string NaoEncontrado = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.5",
              "title": "Not Found",
              "status": 404,
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string IdInvalido = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
              "title": "One or more validation errors occurred.",
              "status": 400,
              "errors": {
                "id": [ "The value 'abc' is not valid." ]
              },
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string SetorInvalido = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
              "title": "One or more validation errors occurred.",
              "status": 400,
              "errors": {
                "setor": [ "The value 'Compras' is not valid." ]
              },
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string EmailAusente = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
              "title": "One or more validation errors occurred.",
              "status": 400,
              "errors": {
                "email": [ "The email field is required." ]
              },
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string EmailEmBranco = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
              "title": "One or more validation errors occurred.",
              "status": 400,
              "errors": {
                "Email": [ "Informe o e-mail." ]
              },
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string DescricaoEmBranco = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
              "title": "One or more validation errors occurred.",
              "status": 400,
              "errors": {
                "Descricao": [ "Informe a descrição do problema." ]
              },
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string MuitasTentativas = """
            {
              "title": "Too Many Requests",
              "status": 429,
              "detail": "Muitas tentativas de login. Tente de novo em 15 minutos.",
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string PropriaConta = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.1",
              "title": "Bad Request",
              "status": 400,
              "detail": "Você não pode excluir a própria conta.",
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        public const string EmailRepetido = """
            {
              "type": "https://tools.ietf.org/html/rfc9110#section-15.5.10",
              "title": "Conflict",
              "status": 409,
              "detail": "Já existe um usuário com esse e-mail.",
              "traceId": "00-6b1f0c2d9e8a47b3a5d4c3b2a1f0e9d8-7c6b5a4938271605-00"
            }
            """;

        // ---------- Autenticação e usuários ----------

        public const string LoginCorpo = """
            {
              "email": "helena@empresa.com",
              "senha": "sua-senha"
            }
            """;

        public const string LoginAceito = """
            {
              "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
              "usuario": {
                "id": 2,
                "nome": "Helena Prado",
                "email": "helena@empresa.com",
                "perfil": "Gerente",
                "setor": "Qualidade"
              }
            }
            """;

        public const string Gerente = """
            {
              "id": 2,
              "nome": "Helena Prado",
              "email": "helena@empresa.com",
              "perfil": "Gerente",
              "setor": "Qualidade"
            }
            """;

        public const string ListaUsuarios = """
            [
              {
                "id": 1,
                "nome": "Marina Duarte",
                "email": "marina@empresa.com",
                "perfil": "Administrador",
                "setor": "Nenhum"
              },
              {
                "id": 2,
                "nome": "Helena Prado",
                "email": "helena@empresa.com",
                "perfil": "Gerente",
                "setor": "Qualidade"
              },
              {
                "id": 5,
                "nome": "Renata Azevedo",
                "email": "renata@empresa.com",
                "perfil": "Emitente",
                "setor": "Nenhum"
              }
            ]
            """;

        public const string ListaGerentes = """
            [
              {
                "id": 2,
                "nome": "Helena Prado",
                "email": "helena@empresa.com",
                "perfil": "Gerente",
                "setor": "Qualidade"
              }
            ]
            """;

        public const string CriarGerente = """
            {
              "nome": "Helena Prado",
              "email": "helena@empresa.com",
              "senha": "senha-inicial",
              "perfil": "Gerente",
              "setor": "Qualidade"
            }
            """;

        public const string CriarEmitente = """
            {
              "nome": "Renata Azevedo",
              "email": "renata@empresa.com",
              "senha": "senha-inicial",
              "perfil": "Emitente",
              "setor": "Nenhum"
            }
            """;

        public const string AtualizarSemSenha = """
            {
              "nome": "Helena Prado",
              "email": "helena@empresa.com",
              "senha": "",
              "perfil": "Gerente",
              "setor": "Qualidade"
            }
            """;

        public const string AtualizarComSenha = """
            {
              "nome": "Helena Prado",
              "email": "helena@empresa.com",
              "senha": "nova-senha",
              "perfil": "Gerente",
              "setor": "Qualidade"
            }
            """;

        // ---------- Ordens de serviço ----------

        public const string ListaVazia = "[]";

        public const string CriarOrdem = """
            {
              "descricao": "Vazamento de óleo no cabeçote",
              "equipamento": "Torno CNC Romi Centur 30D",
              "acaoTomada": "Máquina bloqueada e bandeja de contenção instalada."
            }
            """;

        public const string OrdemEmitida = """
            {
              "id": 46,
              "descricao": "Vazamento de óleo no cabeçote",
              "equipamento": "Torno CNC Romi Centur 30D",
              "acaoTomada": "Máquina bloqueada e bandeja de contenção instalada.",
              "dataEmissao": "2026-12-23T17:30:15.3892239Z",
              "status": "AguardandoAssinaturas",
              "emitenteId": 5,
              "emitenteNome": "Renata Azevedo",
              "emitenteSetor": "Nenhum",
              "qualidadeAssinou": false,
              "engenhariaAssinou": false,
              "producaoAssinou": false
            }
            """;

        public const string OrdemEmAssinatura = """
            {
              "id": 46,
              "descricao": "Vazamento de óleo no cabeçote",
              "equipamento": "Torno CNC Romi Centur 30D",
              "acaoTomada": "Máquina bloqueada e bandeja de contenção instalada.",
              "dataEmissao": "2026-12-23T17:30:15.3892239",
              "status": "AguardandoAssinaturas",
              "emitenteId": 5,
              "emitenteNome": "Renata Azevedo",
              "emitenteSetor": "Nenhum",
              "qualidadeAssinou": false,
              "engenhariaAssinou": true,
              "producaoAssinou": false
            }
            """;

        public const string OrdemConcluida = """
            {
              "id": 45,
              "descricao": "Falha intermitente no CLP",
              "equipamento": "Prensa hidráulica de 80 t",
              "acaoTomada": "Módulo de entrada substituído e programa recarregado.",
              "dataEmissao": "2026-12-20T11:05:42.1175210",
              "status": "Concluida",
              "emitenteId": 5,
              "emitenteNome": "Renata Azevedo",
              "emitenteSetor": "Nenhum",
              "qualidadeAssinou": true,
              "engenhariaAssinou": true,
              "producaoAssinou": true
            }
            """;

        public const string ListaOrdens = "[" + OrdemEmAssinatura + "," + OrdemConcluida + "]";

        public const string ListaPendentes = "[" + OrdemEmAssinatura + "]";
    }
}
