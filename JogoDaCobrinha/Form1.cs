using Timer = System.Windows.Forms.Timer;

namespace JogoDaCobrinha
{
    // Classe principal da janela do jogo
    public partial class Form1 : Form
    {
        // Timer responsável por atualizar o jogo
        // Funciona como um loop
        Timer temporizadorDoJogo = new Timer();

        // Cria objeto da cobrinha
        Cobrinha cobrinha = new Cobrinha();

        // Variavel que armazena a posição atual da comida
        Point posicaoDaComida;

        // Gera números aleatórios
        // Usamos para criar a comida em posições diferentes
        Random geradorAleatorio = new Random();

        // Tamanho de cada quadrado do jogo
        int tamanhoDoBloco = 20;

        // Quantidade de colunas no mapa
        int QuantidadeDeColunas = 30;

        // Quantidade de linhas no mapa
        int QuantidadeDeLinhas = 22;

        // Guardar a pontuação do jogador
        int pontuacao = 0; 

        // Construtor da janela do jogo
        // Executa automaticamente quando o jogo inicia
        public Form1()
        {
            // Inicializa os componenetes do Windows Forms
            InitializeComponent();

            // Configura janela
            ConfigurarJanela();


            // Criar a primeira comida
            CriarNovaComida();

            // Tempo entre cada atualização do jogo
            temporizadorDoJogo.Interval = 120;

            // Evento executado a cads "Tick" do timer
            // A cada 120 milissegundos o timer dispara um evento.
            // Esse evento é o Tick
            // Quando acontecer um Tick, executa o evento "AtualizarJogo"
            temporizadorDoJogo.Tick += AtualizarJogo;

            // Inicia o timer
            temporizadorDoJogo.Start();

            // Evento responsável por desenhar na tela
            this.Paint += DesenharJogo;

            // Evento responsável por detectar teclas
            this.KeyDown += DetectarTeclasPressionadas;
        }

        // Configurações da janela
        private void ConfigurarJanela()
        {
            // Titulo da janela
            this.Text = "Jogo da Cobrinha";

            // Largura da janela
            this.Width = 650;

            // Altura da janela
            this.Height = 550;

            // Centraliza a janela na tela
            this.StartPosition = FormStartPosition.CenterScreen;

            // Cor de fundo da janela 
            this.BackColor = Color.Black; 

            // Evita piscadas durante a renderização (renderizar -> mostrar na tela)
            this.DoubleBuffered = true;

            // Permite capturar as teclas do teclado
            this.KeyPreview = true;
        }

        // Método é chamado sempre pelo Timer
        // sender -> quem disparou o evento -> Timer
        // e -> informações extras do evento, tick não envia quase nenhuma informação extra
        // Então ele usa: EventArgs.Empty
        private void AtualizarJogo(object sender, EventArgs e)
        {
            // Calcular a próxima posição da cabeça
            Point novaPosicaoDaCabeca = cobrinha.CalcularNovaPosicaoDaCabeca();

            // Verifica s existe colisão na parede
            bool bateuNaParede = novaPosicaoDaCabeca.X < 0 ||
                                 novaPosicaoDaCabeca.X >= QuantidadeDeColunas || 
                                 novaPosicaoDaCabeca.Y < 0 || 
                                 novaPosicaoDaCabeca.Y >= QuantidadeDeLinhas;

            // Verifica colisão com o próprio corpo
            bool bateuNoCorpo = cobrinha.BateuNoProprioCorpo
                (novaPosicaoDaCabeca);

            // Se bateu em algo
            if(bateuNaParede ||  bateuNoCorpo)
            {
                // Finaliza o jogo
                FinalizarJogo();

                // Interrompe o método
                return;
            }

            // Verifica se a cobrinha comeu a comida
            bool comeuComida = novaPosicaoDaCabeca == posicaoDaComida;

            // Move a cobrinha
            cobrinha.Mover(novaPosicaoDaCabeca, comeuComida);

            // Se comeu a comida
            if(comeuComida)
            {
                // Aumenta a pontuação
                pontuacao++;

                // Cria a nova comida
                CriarNovaComida();
            }

            // Solicita redesenho da tela
            this.Invalidate();
        }

        // Método responsável por desenhar tudo na tela
        private void DesenharJogo(object sender, PaintEventArgs e)
        {
            // Objeto gráfico usado para desenhar
            Graphics tela = e.Graphics;

            // Desenha os elementos do jogo
            // METODO DE DESENHO DE PONTUAÇÃO
            DesenharPontuacao(tela);

            // MÉTODO DE DESENHO DA COBRINHA
            DesenharCobrinha(tela);

            // MÉTODO DE DESENHO DA COMIDA
            DesenharComida(tela);
        }

        // Desenhar pontuação 

        private void DesenharPontuacao(Graphics tela)
        {
            tela.DrawString(
                // Texto exibido
                $"Pontuação: {pontuacao}",

                // Fonte do texto
                new Font("Arial", 16, FontStyle.Bold),

                // Cor do texto
                Brushes.White,

                // Posição X
                10,

                // Posição Y
                10
                );
        }

        private void DesenharCobrinha(Graphics tela)
        {
            // Percorre todas as partes do corpo
            foreach(Point parteDoCorpo in cobrinha.PartesDoCorpo)
            {
                // Desenha um retângulo para cada parte do corpo
                tela.FillRectangle(

                    // Cor da cobrinha
                    Brushes.LimeGreen,

                    // Posição X
                    parteDoCorpo.X * tamanhoDoBloco,

                    // Posição Y
                    parteDoCorpo.Y * tamanhoDoBloco + 50,

                    // Largura do bloco
                    tamanhoDoBloco - 2,

                    // Altura do bloco
                    tamanhoDoBloco - 2
                    );
            }
        }

        private void DesenharComida(Graphics tela)
        {
            // Desenhar um círculo vermelho

            tela.FillEllipse(
                // Cor da comida
                Brushes.Red,

                // Posição X
                posicaoDaComida.X * tamanhoDoBloco,

                // Posição Y
                posicaoDaComida.Y * tamanhoDoBloco + 50,

                // Largura
                tamanhoDoBloco - 2,

                // Altura
                tamanhoDoBloco - 2
                );
        }

        // Detectar teclas pressionadas
        private void DetectarTeclasPressionadas(object sender, KeyEventArgs e)
        {
            // Seta pra cima
            if(e.KeyCode == Keys.Up)
            {
                // 0 horizontal e -1 vertical
                cobrinha.MudarDirecao(0, -1);
            }

            // Seta pra baixo
            else if(e.KeyCode == Keys.Down)
            {
                // 0 horizontal e 1 vertical
                cobrinha.MudarDirecao(0, 1);
            }

            // Seta pra esquerda
            else if(e.KeyCode == Keys.Left)
            {
                // -1 horizontal e 0 vertical
                cobrinha.MudarDirecao(-1, 0);
            }

            // Seta pra direita
            else if (e.KeyCode == Keys.Right)
            {
                // 1 horizontal e 0 vertical
                cobrinha.MudarDirecao(1, 0);
            }
        }

        // Criar comida em posição aleatória
        private void CriarNovaComida()
        {
            // Gera posição x aleatória
            int posicaoX = geradorAleatorio.Next(0, QuantidadeDeColunas);

            // gera posição y aleatória
            int posicaoY = geradorAleatorio.Next(0, QuantidadeDeLinhas);

            // Define a posição da comida
            posicaoDaComida = new Point(posicaoX, posicaoY);
        }

        // Finaliza o jogo
        private void FinalizarJogo()
        {
            // Para o timer
            temporizadorDoJogo.Stop();

            // Mostra mensagem final
            MessageBox.Show(
                $"Fim de jogo!\nPontuação: {pontuacao}"
                );

            // Reinicia o jogo
            ReiniciarJogo();
        }

        // Reinicia todas as informações do jogo
        private void ReiniciarJogo()
        {
            // Reiniciar cobrinha
            cobrinha.Reiniciar();

            // Zerar pontuação 
            pontuacao = 0;

            // Criar nova comida
            CriarNovaComida();

            // Inicia o timer novamente
            temporizadorDoJogo.Start();
        }
    }
}
