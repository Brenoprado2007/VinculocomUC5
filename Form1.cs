using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VinculocomUC5
{
    public partial class Form1 : Form
    {

        private OpenFileDialog leitura = new OpenFileDialog();
        private SaveFileDialog salvamento = new SaveFileDialog();
        private string caminho;
        private object linha;

        public Form1()
        {
            InitializeComponent();
        }
        /// <summary>
        /// AO CLICAR O CODDIGO IRA VISUALIZAR OS DADOS
        /// </summary>
        /// <param name="sender">Botão de btnObterDados</param>
        /// <param name="e"></param>
        private void bntObterDados_Click(object sender, EventArgs e)
        {
            //VAMOS VOLTAR NESSA BOSTA DE LINHA
            leitura.Title = "Selecione o arquivo que contem os dados";
            //VERFICAR SE DEU TUDO CERTO AO CLICAR EM OM, APOS SELCIONAR O DADO 
            //SE AO OBTER O CAMINHO DEU CERTP, CONTINUA, CASO CONTRARIO ENCERRA.
            if (leitura.ShowDialog() != DialogResult.OK) return;
            //OBTENDO O CAMINHO  DP ARQUIVO 
            caminho = leitura.FileName;
            try
            {
                //AO DIGITAR O COMANDO LEMBRESSE DE CLICAR NA LAMPADA COM X E DPS EM USING SYSTEM.IO;

                var textoLido = File.ReadAllText(caminho);
                string[] linhas = textoLido.ToString().Split('\n');
                foreach (string linha in linhas) lViewDados.Items.Add(linha);          
               
            }

            catch (Exception erro)
            { 

                MessageBox.Show(erro.Message);

            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
            
    
}
