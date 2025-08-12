using System.Diagnostics;

namespace mathgamesss
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        //Definimos las variables para el timer 
        private Stopwatch stopwatch;
        private IDispatcherTimer timer;
        private bool juegoIniciado = false;


        public MainPage()
        {
            InitializeComponent();
            InicializarTimer();
            SetUpGame();
        } 
          /// Inicializa el timer y el cronómetro
         
        private void InicializarTimer()
        {
            stopwatch = new Stopwatch();
            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromMilliseconds(100); // Actualizar cada 100ms
            timer.Tick += Timer_Tick;
        }

      
        /// Evento que se ejecuta cada tick del timer para actualizar el display del tiempo
        
        private void Timer_Tick(object sender, EventArgs e)
        {
            if (stopwatch.IsRunning)
            {
                var elapsed = stopwatch.Elapsed;
                lblTimer.Text = $"Tiempo: {elapsed.Minutes:00}:{elapsed.Seconds:00}";
            }
        }

        /// Inicia el cronómetro 
        
        private void IniciarTimer()
        {
            if (!juegoIniciado)
            {
                stopwatch.Start();
                timer.Start();
                juegoIniciado = true;
            }
        }

        
        /// Detiene el cronómetro del juego
       
        private void DetenerTimer()
        {
            stopwatch.Stop();
            timer.Stop();
        }

       
        /// Reinicia el cronómetro del juego
      
        private void ReiniciarTimer()
        {
            DetenerTimer();
            stopwatch.Reset();
            lblTimer.Text = "Tiempo: 00:00";
            juegoIniciado = false;
        }

        
        /// Este método hace una lista de emojis que se almacenan en una lista llamada animalEmoji
        /// y los distribuye en diferentes pocisiones aleatoriamente
       
        private void SetUpGame()
        {
            List<string> animalEmoji = new List<string>()
            {
                "🐶","🐶",
                "🐵","🐵",
                "🦑","🦑",
                "🐘","🐘",
                "🦓","🦓",
                "🦒","🦒",
                "🐍","🐍",
                "🐬","🐬",
            };

            // Hacer todos los botones visibles y reiniciar su texto
            foreach (Button button in Grid1.Children.OfType<Button>())
            {
                button.IsVisible = true;
                button.Text = "?";
            }

            // Redistribuir emojis aleatoriamente
            RedistribuirEmojis(animalEmoji);
        }

        /// <summary>
        /// Redistribuye los emojis aleatoriamente solo en los botones visibles
        /// </summary>
        /// <param name="emojisParaDistribuir">Lista de emojis a distribuir</param>
        private void RedistribuirEmojis(List<string> emojisParaDistribuir)
        {
            Random random = new Random();

            // Obtener solo los botones visibles
            var botonesVisibles = Grid1.Children.OfType<Button>().Where(b => b.IsVisible).ToList();

            // Crear una copia de la lista para poder modificarla
            var emojisDisponibles = new List<string>(emojisParaDistribuir);

            // Mezclar usando Fisher-Yates
            for (int i = emojisDisponibles.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);
                string temp = emojisDisponibles[i];
                emojisDisponibles[i] = emojisDisponibles[j];
                emojisDisponibles[j] = temp;
            }

            // Asignar los emojis mezclados a los botones visibles
            for (int i = 0; i < botonesVisibles.Count && i < emojisDisponibles.Count; i++)
            {
                botonesVisibles[i].Text = emojisDisponibles[i];
            }
        }

        Button ultimoButtonClicked;
        bool encontrandoMatch = false;

        /// <summary>
        /// Este método juega con los botones, si se presionan dos botones con el mismo emoji ambos desaparecen, 
        /// sino el botón vuelve a aparecer. Cuando se encuentra una pareja, redistribuye los emojis restantes.
        /// </summary>
        /// <param name="sender">se genera con el método del evento</param>
        /// <param name="e">se genera con el método del evento</param>
        private async void Button_Clicked(object sender, EventArgs e)
        {
            Button button = sender as Button;

            // Evitar que se haga clic en botones invisibles
            if (!button.IsVisible)
                return;

            // Iniciar el timer al primer clic
            IniciarTimer();

            if (encontrandoMatch == false)
            {
                button.IsVisible = false;
                ultimoButtonClicked = button;
                encontrandoMatch = true;
            }
            else if (button == ultimoButtonClicked)
            {
                // Evitar que se haga clic en el mismo botón dos veces
                return;
            }
            else if (button.Text == ultimoButtonClicked.Text)
            {
                // ¡PAREJA ENCONTRADA!
                button.IsVisible = false;
                encontrandoMatch = false;

                // Verificar si se ganó el juego antes de redistribuir
                if (VerificarVictoria())
                {
                    return; // Si ganó, no redistribuir
                }

                // Esperar un momento para que el usuario vea la pareja encontrada
                await Task.Delay(500);

                // Redistribuir los emojis restantes
                await RedistribuirEmojisRestantes();
            }
            else
            {
                ultimoButtonClicked.IsVisible = true;
                encontrandoMatch = false;
            }
        }

        /// <summary>
        /// Redistribuye aleatoriamente los emojis de los botones que aún están visibles
        /// </summary>
        private async Task RedistribuirEmojisRestantes()
        {
            // Obtener los botones visibles
            var botonesVisibles = Grid1.Children.OfType<Button>().Where(b => b.IsVisible).ToList();

            if (botonesVisibles.Count == 0)
                return;

            // Obtener los emojis actuales de los botones visibles
            var emojisActuales = new List<string>();
            foreach (Button btn in botonesVisibles)
            {
                emojisActuales.Add(btn.Text);
            }

            // Efecto visual: ocultar temporalmente los botones
            foreach (Button btn in botonesVisibles)
            {
                btn.Text = "?";
            }

            // Esperar un poco para el efecto visual
            await Task.Delay(300);

            // Redistribuir los emojis aleatoriamente
            RedistribuirEmojis(emojisActuales);
        }

        /// <summary>
        /// Verifica si todos los pares han sido encontrados
        /// </summary>
        /// <returns>True si se ganó el juego, False si aún quedan pares por encontrar</returns>
        private bool VerificarVictoria()
        {
            bool todosInvisibles = true;
            foreach (Button button in Grid1.Children.OfType<Button>())
            {
                if (button.IsVisible)
                {
                    todosInvisibles = false;
                    break;
                }
            }

            if (todosInvisibles)
            {
                // Detener el timer cuando se gana
                DetenerTimer();

                var tiempoTotal = stopwatch.Elapsed;
                string mensaje = $"¡Has encontrado todos los pares!\nTiempo total: {tiempoTotal.Minutes:00}:{tiempoTotal.Seconds:00}";

                DisplayAlert("¡Felicidades!", mensaje, "OK");
                return true;
            }

            return false;
        }

        /// <summary>
        /// Reinicia el juego con una nueva distribución aleatoria
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void NuevoJuego_Clicked(object sender, EventArgs e)
        {
            // Reiniciar el timer
            ReiniciarTimer();

            // Reiniciar el juego
            SetUpGame();
            encontrandoMatch = false;
            ultimoButtonClicked = null;
        }
    }
}
            

       
    