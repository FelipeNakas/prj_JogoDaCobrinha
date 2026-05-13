namespace JogoDaCobrinha
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        /// [STAThread] -> É necessário para componentes gráficos do Windows Forms funcionarem corretamente
        [STAThread]
        static void Main()
        {
            // Ativa o visual moderno do Windows
            // Sem isso, os botões e componentes ficam com aparência antiga
            Application.EnableVisualStyles();

            // Configuração para compatibilidade de renderização (renderizar -> Mostrar na tela) de texto
            // False -> Usa o mecanismo mais moderno
            Application.SetCompatibleTextRenderingDefault(false);

            // Inicia a aplicação 
            // Abre a janela Form1
            // Enquanto o form estiver aberto, o programa comtinuará executando
            Application.Run(new Form1());
        }
    }
}