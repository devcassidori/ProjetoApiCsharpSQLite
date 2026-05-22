using System;
using System.Collections.Generic;
using System.Net.Http;
using Newtonsoft.Json;
using DesktopClient;
namespace DesktopClient
{
    public partial class Form1 : Form
    {

        private int produtoIdSelecionado = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await CarregarDados();
        }

        private async Task CarregarDados()
        {
            using (HttpClient client = new HttpClient())
            {
                // PRODUTOS
                var responseProdutos = await client.GetAsync(
                    "https://localhost:7132/api/Produtos");

                var jsonProdutos =
                    await responseProdutos.Content.ReadAsStringAsync();

                var produtos =
                    JsonConvert.DeserializeObject<List<ProdutoDTO>>(jsonProdutos);

                dataGridView1.DataSource = produtos;

                // CATEGORIAS
                var responseCategorias = await client.GetAsync(
                    "https://localhost:7132/api/Categorias");

                var jsonCategorias =
                    await responseCategorias.Content.ReadAsStringAsync();

                var categorias =
                    JsonConvert.DeserializeObject<List<CategoriaDTO>>(jsonCategorias);

                cbCategorias.DataSource = categorias;

                cbCategorias.DisplayMember = "Nome";

                cbCategorias.ValueMember = "Id";
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            using (HttpClient client = new HttpClient())
            {
                var produto = new
                {
                    nome = txtNome.Text,
                    preco = decimal.Parse(txtPreco.Text),
                    categoriaId = Convert.ToInt32(cbCategorias.SelectedValue)
                };

                var json =
                    JsonConvert.SerializeObject(produto);

                var content = new StringContent(
                    json,
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await client.PostAsync(
                    "https://localhost:7132/api/Produtos",
                    content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Produto adicionado!");

                    await CarregarDados();
                }
                else
                {
                    MessageBox.Show("Erro ao adicionar produto.");
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtPreco_TextChanged(object sender, EventArgs e)
        {

        }

        private async void btnExcluir_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                int id = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["Id"].Value);

                using (HttpClient client = new HttpClient())
                {
                    var response = await client.DeleteAsync(
                        $"https://localhost:7132/api/Produtos/{id}");

                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Produto excluído!");

                        await CarregarDados();
                    }
                    else
                    {
                        MessageBox.Show("Erro ao excluir.");
                    }
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                produtoIdSelecionado = Convert.ToInt32(
                    dataGridView1.CurrentRow.Cells["Id"].Value);

                txtNome.Text =
                    dataGridView1.CurrentRow.Cells["Nome"].Value.ToString();

                txtPreco.Text =
                    dataGridView1.CurrentRow.Cells["Preco"].Value.ToString();
            }
        }

        private async void btnAtualizar_Click(object sender, EventArgs e)
        {
            using (HttpClient client = new HttpClient())
            {
                var produto = new
                {
                    id = produtoIdSelecionado,
                    nome = txtNome.Text,
                    preco = decimal.Parse(txtPreco.Text),
                    categoriaId = Convert.ToInt32(cbCategorias.SelectedValue)
                };

                var json =
                    JsonConvert.SerializeObject(produto);

                var content = new StringContent(
                    json,
                    System.Text.Encoding.UTF8,
                    "application/json");

                var response = await client.PutAsync(
                    $"https://localhost:7132/api/Produtos/{produtoIdSelecionado}",
                    content);

                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Produto atualizado!");

                    await CarregarDados();
                }
                else
                {
                    MessageBox.Show("Erro ao atualizar.");
                }
            }
        }
    }
}
