using System;
using System.Drawing;
using System.Windows.Forms;

namespace Count_Calcu_la
{
    public partial class Form1 : Form
    {
        //track state
        double resultValue = 0;
        string operationPerformed = "";
        bool isOperationPerformed = false;

        // easter-egg fields (glitch only, no video)
        private Timer glitchTimer;
        private Timer durationTimer;
        private Size originalSize;
        private Point originalLocation;
        private Color originalBackColor;
        private bool isEasterActive = false;
        private Random rnd = new Random();
        private const int EasterDurationMs = 10000;

        public Form1()
        {
            InitializeComponent();
            // intentionally do not wire Form.Click here; Designer already wires events.
            // (Avoid duplicate wiring that can cause unexpected sender types.)
            
            // initialize timers
            glitchTimer = new Timer { Interval = 150 };
            glitchTimer.Tick += GlitchTimer_Tick;

            durationTimer = new Timer { Interval = EasterDurationMs };
            durationTimer.Tick += DurationTimer_Tick;
        }

        //default state when form loads
        private void Form1_Load(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        //handles all digit buttons (0-9) and the decimal point
        private void Digit_Click(object sender, EventArgs e)
        {
            if ((textBox1.Text == "0") || (isOperationPerformed))
                textBox1.Clear();

            isOperationPerformed = false;

            // guard: only proceed if sender is a Button
            if (!(sender is Button button))
                return;

            if (button.Text == ".")
            {
                if (!textBox1.Text.Contains("."))
                    textBox1.Text = textBox1.Text + button.Text;
            }
            else
            {
                textBox1.Text = textBox1.Text + button.Text;
            }

            // easter-egg trigger: when user enters exactly "666"
            if (!isEasterActive && textBox1.Text == "666")
            {
                StartEasterEgg();
                // optionally reset display after trigger:
                // textBox1.Text = "0";
            }
        }

        //handles operation buttons (+, -, ×, ÷)
        private void Operator_Click(object sender, EventArgs e)
        {
            // guard: ignore non-button senders (prevents InvalidCastException when form is clicked)
            if (!(sender is Button button))
                return;

            if (resultValue != 0)
            {
                // trigger the equals logic if an operation is already pending
                button15.PerformClick();

                operationPerformed = button.Text;
                isOperationPerformed = true;
            }
            else
            {
                operationPerformed = button.Text;
                double parsed;
                if (double.TryParse(textBox1.Text, out parsed))
                {
                    resultValue = parsed;
                }
                else
                {
                    resultValue = 0;
                }
                isOperationPerformed = true;
            }
        }

        //the logic for performing the calculation
        private void buttonEqual_Click(object sender, EventArgs e)
        {
            try
            {
                double current = double.Parse(textBox1.Text);

                switch (operationPerformed)
                {
                    case "+":
                        textBox1.Text = (resultValue + current).ToString();
                        break;
                    case "-":
                    case "−": // accept unicode minus as well
                        textBox1.Text = (resultValue - current).ToString();
                        break;
                    case "×":
                    case "x":
                        textBox1.Text = (resultValue * current).ToString();
                        break;
                    case "÷":
                    case "/":
                        if (current != 0)
                            textBox1.Text = (resultValue / current).ToString();
                        else
                            textBox1.Text = "Cannot divide by zero";
                        break;
                    default:
                        //no operation to perform
                        break;
                }

                //update resultValue to the new total for chained operations
                double parsedResult;
                if (double.TryParse(textBox1.Text, out parsedResult))
                    resultValue = parsedResult;
                else
                    resultValue = 0;

                operationPerformed = "";
                isOperationPerformed = true;
            }
            catch (FormatException)
            {
                textBox1.Text = "Error";
            }
            catch (OverflowException)
            {
                textBox1.Text = "Overflow";
            }
        }

        //handles the full Clear (C) button
        private void buttonC_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
            resultValue = 0;
            operationPerformed = "";
            isOperationPerformed = false;
        }

        //handles the Clear Entry (CE) button
        private void buttonCE_Click(object sender, EventArgs e)
        {
            textBox1.Text = "0";
        }

        //if there are additional auto-generated empty handlers wired in the designer,
        //provide them as no-ops to avoid missing-method runtime errors.
        private void button17_Click(object sender, EventArgs e) { }

        // --- Easter-egg implementation (glitch only) ---

        private void StartEasterEgg()
        {
            if (isEasterActive) return;
            isEasterActive = true;

            // store original visuals
            originalSize = this.Size;
            originalLocation = this.Location;
            originalBackColor = this.BackColor;

            // double the form size for a "doubled" effect (best-effort, keep on-screen)
            try
            {
                var screenArea = Screen.FromControl(this).WorkingArea;
                var newWidth = Math.Min(originalSize.Width * 2, screenArea.Width);
                var newHeight = Math.Min(originalSize.Height * 2, screenArea.Height);
                this.Size = new Size(newWidth, newHeight);
                this.Location = new Point(
                    Math.Max(0, (screenArea.Width - this.Width) / 2) + screenArea.Left,
                    Math.Max(0, (screenArea.Height - this.Height) / 2) + screenArea.Top
                );
            }
            catch { /* best-effort resize */ }

            // start glitch visual timer and duration timer
            glitchTimer.Start();
            durationTimer.Start();
        }

        private void GlitchTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                // toggle background color quickly and jitter the form
                this.BackColor = (this.BackColor == originalBackColor) ? Color.Magenta : originalBackColor;

                // jitter location modestly
                this.Location = new Point(
                    originalLocation.X + rnd.Next(-20, 21),
                    originalLocation.Y + rnd.Next(-20, 21)
                );
            }
            catch { /* ignore UI errors during glitch */ }
        }

        private void DurationTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                glitchTimer.Stop();
                durationTimer.Stop();

                this.BackColor = originalBackColor;
                this.Size = originalSize;
                this.Location = originalLocation;
            }
            catch { /* ignore restore errors */ }
            finally
            {
                isEasterActive = false;
            }
        }
    }
}