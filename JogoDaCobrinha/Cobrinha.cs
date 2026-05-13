using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JogoDaCobrinha
{
    public class Cobrinha
    {
        // Lista que armazena todas as partes do corpo da cobrinha
        // Cada point representa uma posição no jogo (coordenadas x e y)
        public List<Point> PartesDoCorpo { get; private set; }

        // Direção horizontal ->
        // 1 = direita
        // -1 = esquerda
        // 0 sem movimento horizontal
        public int DirecaoHoriziontal { get; private set;  }

        // Direção vertical ->
        // 1 = baixo
        // -1 = cima
        // 0 = sem movimento vertical
        public int DirecaoVertical { get; private set; }

        // Construtor da classe
        // Executa automaticamente quando criamos um objeto cobrinha
        public Cobrinha()
        {
            // Cria a lista vazia
            PartesDoCorpo = new List<Point>();

            // Inicializar a cobrinha
            Reiniciar();
        }

        // Método responsável por reiniciar o jogo
        public void Reiniciar()
        {
            // Limpa as partes do corpo da cobrinha
            PartesDoCorpo.Clear();

            // Adicionar a cabeça da cobrinha
            // Define a posição 
            // A cobrinha começa na posiçao x=5 e y=5
            PartesDoCorpo.Add(new Point(5, 5));

            // Define a direção inicial para a direita
            DirecaoHoriziontal = 1;

            // Sem movimento vertical
            DirecaoVertical = 0;
        }

        // Retornar a cabeça da cobrinha
        // A cabeça sempre fica na posição 0 da lista
        public Point ObterCabeca()
        {
            return PartesDoCorpo[0];
        }

        // Cslcula a próxima posição da cabeça
        public Point CalcularNovaPosicaoDaCabeca()
        {
            // Obter a posição atual da cabeça
            Point cabecaAtual = ObterCabeca();

            // Retorna uma nova posição
            // Soma a direção atual nas coordenadas x e y
            return new Point(
                cabecaAtual.X + DirecaoHoriziontal,
                cabecaAtual.Y + DirecaoVertical
                );
        }

        // Mover a cobrinha
        public void Mover(Point novaPosicaoDaCabeca, bool comeuComida)
        {
            // Adiciona a nova cabeça no inicio da lista
            PartesDoCorpo.Insert(0, novaPosicaoDaCabeca);

            if (!comeuComida)
            {
                // Remover a última parte do corpo
                // Isso cria o efeito de movimento
                PartesDoCorpo.RemoveAt(PartesDoCorpo.Count - 1);
            }

            // Se comeu comida:
            // NÃO remove o último bloco
            // Assim a cobrinha cresce
        }

        // Alterar a direção da cobrinha
        public void MudarDirecao(int novaDirecaoHorizontal, int novaDirecaoVertical)
        {
            // Verifica se o jogador está tentando voltar para trás
            // Exemplo:
            // Se estiver indo para DIREITA: DirecaoHorizontal = 1
            // e tentar ir para ESQUERDA: novaDirecaoHorizontal = -1
            // A soma fica 1 + (-1) = 0
            bool estaTentandoVoltar = DirecaoHoriziontal + novaDirecaoHorizontal == 0 && DirecaoVertical + novaDirecaoVertical == 0;

            // Só muda a direção SENÃO estiver tentando voltar
            if(!estaTentandoVoltar)
            {
                DirecaoHoriziontal = novaDirecaoHorizontal;
                DirecaoVertical = novaDirecaoVertical;
            }
        
        }

        // Verifica se a cobrinha bateu no próprio corpo
        public bool BateuNoProprioCorpo(Point novaPosicaodaCabeca)
        {
            // Retorna TRUE se a posição já existir no corpo
            // Retorna FALSE senão existir
            // "Essa posição já existe dentro da lista?" Se sim, então a cobrinha bateu nela mesmo
            return PartesDoCorpo.Contains(novaPosicaodaCabeca);
        }
    }
}
