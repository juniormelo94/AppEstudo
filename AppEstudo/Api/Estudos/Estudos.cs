using AppEstudo.Api.Requests;
using AppEstudo.Models.Collections;
using AppEstudo.Models.Forms;
using AppEstudo.Models.Resources;
using AppEstudo.Models.Tables;
using MudBlazor;
using MudBlazor.Charts;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppEstudo.Api.Estudos
{
    public class Estudos
    {
        const string _baseUrl = "http://127.0.0.1:8000";

        #region Auth
        public async Task<AuthResource?> Logar(LoginForm loginForm)
        {
            var requestBody = new
            {
                email = loginForm.Email,
                password = loginForm.Senha
            };

            var request = new Request();
            string responseString = await request.PostAsync($"{_baseUrl}/api/logar", data: requestBody);
            return JsonConvert.DeserializeObject<AuthResource>(responseString);
        }

        public async Task<AuthResource?> Deslogar(string token)
        {
            var request = new Request();
            string responseString = await request.PostAsync($"{_baseUrl}/api/deslogar", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<AuthResource>(responseString);
        }
        #endregion

        #region Usuarios
        public async Task<UsersCollection?> UsuariosListar(string token, string? filtros = null)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/users{filtros}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<UsersCollection>(responseString);
        }

        public async Task<UsersResource?> UsuariosCriar(string token, Users usuario)
        {
            var request = new Request();
            string responseString = await request.PostAsync($"{_baseUrl}/api/users", authorization: $"Bearer {token}", data: usuario);
            return JsonConvert.DeserializeObject<UsersResource>(responseString);
        }

        public async Task<UsersResource?> UsuariosBuscar(string token, int id)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/users/{id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<UsersResource>(responseString);
        }

        public async Task<UsersResource?> UsuariosAtualizar(string token, Users usuario)
        {
            var request = new Request();
            string responseString = await request.PutAsync($"{_baseUrl}/api/users/{usuario.id}", authorization: $"Bearer {token}", data: usuario);
            return JsonConvert.DeserializeObject<UsersResource>(responseString);
        }

        public async Task<UsersResource?> UsuariosDeletar(string token, Users usuario)
        {
            var request = new Request();
            string responseString = await request.DeleteAsync($"{_baseUrl}/api/users/{usuario.id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<UsersResource>(responseString);
        }
        #endregion

        #region Disciplinas
        public async Task<DisciplinasCollection?> DisciplinasListar(string token, string? filtros = null)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/disciplinas{filtros}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<DisciplinasCollection>(responseString);
        }

        public async Task<DisciplinasResource?> DisciplinasCriar(string token, Disciplinas disciplina)
        {
            var request = new Request();
            string responseString = await request.PostAsync($"{_baseUrl}/api/disciplinas", authorization: $"Bearer {token}", data: disciplina);
            return JsonConvert.DeserializeObject<DisciplinasResource>(responseString);
        }

        public async Task<DisciplinasResource?> DisciplinasBuscar(string token, int id)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/disciplinas/{id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<DisciplinasResource>(responseString);
        }

        public async Task<DisciplinasResource?> DisciplinasAtualizar(string token, Disciplinas disciplina)
        {
            var request = new Request();
            string responseString = await request.PutAsync($"{_baseUrl}/api/disciplinas/{disciplina.id}", authorization: $"Bearer {token}", data: disciplina);
            return JsonConvert.DeserializeObject<DisciplinasResource>(responseString);
        }

        public async Task<DisciplinasResource?> DisciplinasDeletar(string token, Disciplinas disciplina)
        {
            var request = new Request();
            string responseString = await request.DeleteAsync($"{_baseUrl}/api/disciplinas/{disciplina.id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<DisciplinasResource>(responseString);
        }
        #endregion

        #region Modelos Provas
        public async Task<ModelosProvasCollection?> ModelosProvasListar(string token, string? filtros = null)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/modelosprovas{filtros}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<ModelosProvasCollection>(responseString);
        }

        public async Task<ModelosProvasResource?> ModelosProvasCriar(string token, ModelosProvas modeloProva)
        {
            var request = new Request();
            string responseString = await request.PostAsync($"{_baseUrl}/api/modelosprovas", authorization: $"Bearer {token}", data: modeloProva);
            return JsonConvert.DeserializeObject<ModelosProvasResource>(responseString);
        }

        public async Task<ModelosProvasResource?> ModelosProvasBuscar(string token, int id)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/modelosprovas/{id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<ModelosProvasResource>(responseString);
        }

        public async Task<ModelosProvasResource?> ModelosProvasAtualizar(string token, ModelosProvas modeloProva)
        {
            var request = new Request();
            string responseString = await request.PutAsync($"{_baseUrl}/api/modelosprovas/{modeloProva.id}", authorization: $"Bearer {token}", data: modeloProva);
            return JsonConvert.DeserializeObject<ModelosProvasResource>(responseString);
        }

        public async Task<ModelosProvasResource?> ModelosProvasDeletar(string token, ModelosProvas modeloProva)
        {
            var request = new Request();
            string responseString = await request.DeleteAsync($"{_baseUrl}/api/modelosprovas/{modeloProva.id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<ModelosProvasResource>(responseString);
        }
        #endregion

        #region Questoes
        public async Task<QuestoesCollection?> QuestoesListar(string token, string? filtros = null)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/questoes{filtros}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<QuestoesCollection>(responseString);
        }

        public async Task<QuestoesResource?> QuestoesCriar(string token, Questoes questao)
        {
            var request = new Request();
            string responseString = await request.PostAsync($"{_baseUrl}/api/questoes", authorization: $"Bearer {token}", data: questao);
            return JsonConvert.DeserializeObject<QuestoesResource>(responseString);
        }

        public async Task<QuestoesResource?> QuestoesBuscar(string token, int id)
        {
            var request = new Request();
            string responseString = await request.GetAsync($"{_baseUrl}/api/questoes/{id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<QuestoesResource>(responseString);
        }

        public async Task<QuestoesResource?> QuestoesAtualizar(string token, Questoes questao)
        {
            var request = new Request();
            string responseString = await request.PutAsync($"{_baseUrl}/api/questoes/{questao.id}", authorization: $"Bearer {token}", data: questao);
            return JsonConvert.DeserializeObject<QuestoesResource>(responseString);
        }

        public async Task<QuestoesResource?> QuestoesDeletar(string token, Questoes questao)
        {
            var request = new Request();
            string responseString = await request.DeleteAsync($"{_baseUrl}/api/questoes/{questao.id}", authorization: $"Bearer {token}");
            return JsonConvert.DeserializeObject<QuestoesResource>(responseString);
        }
        #endregion
    }
}
