using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Test_Average
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // The Average method accepts an int array argument
        // and returns the Average of the values in the array.
        private double Average(int[] numbers)
        {
            double total = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                total += numbers[i];
            }
            return total / numbers.Length;
        }

        // The Highest method accepts an int array argument
        // and returns the highest value in that array.
        private int Highest(int[] numbers)
        {
            int highest = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > highest)
                {
                    highest = numbers[i];
                }
            }
            return highest;
        }

        // The Lowest method accepts an int array argument
        // and returns the lowest value in that array.
        private int Lowest(int[] numbers)
        {
            int lowest = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < lowest)
                {
                    lowest = numbers[i];
                }
            }
            return lowest;
        }

        private void getScoresButton_Click(object sender, EventArgs e)
        {
           try
                {
                // Create an array to hold the test scores.
                int[] scores = new int[5];
                // Create a StreamReader object to read the file.
                StreamReader inputFile;
                // Open the file and get a StreamReader object.
                inputFile = File.OpenText("TestScores.txt");
                // Read the test scores from the file into the array.
                for (int index = 0; index < scores.Length; index++)
                {
                    scores[index] = int.Parse(inputFile.ReadLine());
                }
                // Close the file.
                inputFile.Close();
                // Display the test scores in the list box.
                foreach (int score in scores)
                {
                    testScoresListBox.Items.Add(score);
                }
                // Display the average, highest, and lowest test scores.
                
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void testScoresListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
