using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace prakt_zadanie1_2_Gaitov
{
    public partial class MainWindow : Window
    {

        Playlist play_List = new Playlist();

        Shop products = new Shop();

        decimal money = 0;


        public MainWindow()
        {
            InitializeComponent();
        }

        public void Hide2()
        {
            label1.Visibility = Visibility.Hidden;
            label2.Visibility = Visibility.Hidden;
            label3.Visibility = Visibility.Hidden;
            label4.Visibility = Visibility.Hidden;
            label5.Visibility = Visibility.Hidden;
            label6.Visibility = Visibility.Hidden;
            label7.Visibility = Visibility.Hidden;
            label111.Visibility = Visibility.Hidden;
            button1.Visibility = Visibility.Hidden;
            button2.Visibility = Visibility.Hidden;
            textbox1.Visibility = Visibility.Hidden;
            textbox2.Visibility = Visibility.Hidden;
            textbox3.Visibility = Visibility.Hidden;
            textbox4.Visibility = Visibility.Hidden;
        }

        public void Hide1()
        {
            label11.Visibility = Visibility.Hidden;
            textbox22.Visibility = Visibility.Hidden;
            textbox33.Visibility = Visibility.Hidden;
            textbox44.Visibility = Visibility.Hidden;
            button11.Visibility = Visibility.Hidden;
            button22.Visibility = Visibility.Hidden;
            button33.Visibility = Visibility.Hidden;
            button44.Visibility = Visibility.Hidden;
            button55.Visibility = Visibility.Hidden;
        }


        public void updatelabel()
        {
            if (play_List.Count > 0)
            {
                Song song = play_List.CurrentSong();

                info.Content = song.Author + " - " + song.Title;
            }
            else info.Content = "плейлист пуст";
        }





        private void zad1_Click(object sender, RoutedEventArgs e)
        {
            Hide1();

            label1.Visibility = Visibility;
            label2.Visibility = Visibility;
            label3.Visibility = Visibility;
            label4.Visibility = Visibility;
            label5.Visibility = Visibility;
            label6.Visibility = Visibility;
            label7.Visibility = Visibility;
            label111.Visibility = Visibility;
            button1.Visibility = Visibility;
            button2.Visibility = Visibility;
            textbox1.Visibility = Visibility;
            textbox2.Visibility = Visibility;
            textbox3.Visibility = Visibility;
            textbox4.Visibility = Visibility;
        }

        private void zad2_Click(object sender, RoutedEventArgs e)
        {
            Hide2();

            label11.Visibility = Visibility;
            textbox22.Visibility = Visibility;
            textbox33.Visibility = Visibility;
            textbox44.Visibility = Visibility;
            button11.Visibility = Visibility;
            button22.Visibility = Visibility;
            button33.Visibility = Visibility;
            button44.Visibility = Visibility;
            button55.Visibility = Visibility;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (textbox1.Text != "" && textbox2.Text != "" && textbox3.Text != "")
                {
                    int t2 = int.Parse(textbox2.Text);
                    int t3 = int.Parse(textbox3.Text);

                    if (Convert.ToInt32(t2) >= 0 && Convert.ToInt32(t3) >= 0)
                    {
                        products.CreateProduct(textbox1.Text, t2, t3);

                        MessageBox.Show($"{textbox1.Text} добавлено");
                    }
                    else MessageBox.Show("Значение не может быть меньше 1", "Ошибка");
                }
                else MessageBox.Show("Заполните пустые поля", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }



        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            try
            {
                if (textbox4.Text != "")
                {
                    string rez = products.Sell(textbox4.Text);

                    MessageBox.Show(rez);

                    if (rez == "купили")
                    {
                        money = products.Sell(textbox4.Text, money);

                        label111.Content = $"Прибыль - {money}";
                    }
                }
                else MessageBox.Show("Заполните пустые поля", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Некорректный ввод данных", "Ошибка");
            }



        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            try
            {
                if (textbox22.Text != "" && textbox33.Text != "" && textbox44.Text != "")
                {
                    play_List.AddSong(textbox22.Text, textbox33.Text, textbox44.Text);

                    updatelabel();

                    MessageBox.Show("Успешно добавлено", "Успех");
                }
                else MessageBox.Show("Заполните пустые поля", "Ошибка");
            }
            catch
            {
                MessageBox.Show("Ошибка ввода");
            }

        }

        private void button33_Click(object sender, RoutedEventArgs e)
        {
            play_List.LastSong();
            updatelabel();
        }

        private void button55_Click(object sender, RoutedEventArgs e)
        {
            play_List.NextSong();
            updatelabel();
        }

        private void button44_Click(object sender, RoutedEventArgs e)
        {
            if (play_List.Count > 0) play_List.RemSong(0);
            updatelabel();
        }

        private void button22_Click(object sender, RoutedEventArgs e)
        {
            play_List.Clear();
            updatelabel();
        }
    }
}
