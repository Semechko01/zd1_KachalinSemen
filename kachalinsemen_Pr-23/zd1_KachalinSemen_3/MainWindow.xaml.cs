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

namespace zd1_KachalinSemen_3
{
    struct Song
    {
        public string Author;
        public string Title;
        public string Filename;
    }
    public partial class MainWindow : Window
    {
        Playlist PlayList = new Playlist(); //Создание плейлиста
       
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e) //Кнопка под создание новой песни
        {
            if(textAutor.Text.Length == 0 || textTitle.Text.Length == 0)
            {
                MessageBox.Show("Пустая строка");
                return;
            }
            listbox1.Items.Add($"{textTitle.Text} - {textAutor.Text}");
            PlayList.AddSong(textAutor.Text,textTitle.Text,"MusicFile.mp3");
            textAutor.Text = "";
            textTitle.Text = "";
        }

        private void listbox1_SelectionChanged(object sender, SelectionChangedEventArgs e) //Отслеживать когда меняеться индекс выбраной в ListBox
        {
            if (listbox1.SelectedIndex == -1)
                return;
            PlayList.CurrentIndex = listbox1.SelectedIndex;
            var song = PlayList.CurrentSong();
            musicname.Content = $"{song.Author} - {song.Title}";
        }

        private void Button_Click_1(object sender, RoutedEventArgs e) //Назад на 1 индекс песню
        {
            if(listbox1.Items.Count == 0)
            {
                MessageBox.Show("Нет не одной песни");
                return;
            }
            if(PlayList.CurrentIndex == 0)
                PlayList.CurrentIndex = listbox1.Items.Count - 1;
            else
                PlayList.CurrentIndex = PlayList.CurrentIndex - 1;
            var song = PlayList.CurrentSong();
            musicname.Content = $"{song.Author} - {song.Title}";
        }

        private void Button_Click_2(object sender, RoutedEventArgs e) //Вперед на 1 индекс песню
        {
            if (listbox1.Items.Count == 0)
            {
                MessageBox.Show("Нет не одной песни");
                return;
            }
            if (PlayList.CurrentIndex == listbox1.Items.Count - 1)
                PlayList.CurrentIndex = 0;
            else
                PlayList.CurrentIndex = PlayList.CurrentIndex + 1;
            var song = PlayList.CurrentSong();
            musicname.Content = $"{song.Author} - {song.Title}";
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)  //переход к началу списка
        {
            if (listbox1.Items.Count == 0)
            {
                MessageBox.Show("Нет не одной песни");
                return;
            }
            PlayList.CurrentIndex = 0;
            var song = PlayList.CurrentSong();
            musicname.Content = $"{song.Author} - {song.Title}";
        }

        private void Button_Click_4(object sender, RoutedEventArgs e) //переход к концу списка
        {
            if (listbox1.Items.Count == 0)
            {
                MessageBox.Show("Нет не одной песни");
                return;
            }
            PlayList.CurrentIndex = listbox1.Items.Count-1;
            var song = PlayList.CurrentSong();
            musicname.Content = $"{song.Author} - {song.Title}";
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e) //Удаление песни по индексу
        {
            if (listbox1.Items.Count == 0)
            {
                MessageBox.Show("Нет не одной песни");
                return;
            }
            if (listbox1.SelectedIndex == -1)
            {
                MessageBox.Show("Вы не выбрали не одной песни");
                return;
            }
            int index = listbox1.SelectedIndex;
            listbox1.Items.RemoveAt(index);
            PlayList.DeleteSong(index);
        }

        private void ClearButton_Click(object sender, RoutedEventArgs e) //Удаление всех плейсов
        {
            if (listbox1.Items.Count == 0)
            {
                MessageBox.Show("Нет не одной песни");
                return;
            }
            listbox1.Items.Clear();
            PlayList.ClearPlaylist();
        }
    }
}
