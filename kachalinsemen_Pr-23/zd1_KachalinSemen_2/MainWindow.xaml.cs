using System;
using System.Collections.Generic;
using System.Linq;

using System.Windows;
using System.Windows.Controls;

using System.Data;
namespace zd1_KachalinSemen_2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Shop Magnit = new Shop(); //Создает класс магазин для дальнейшей работы с продуктами 
        DataTable table = new DataTable(); //Создает класс DataTable для удобной работы с DataGrid и добавлению в него свойств
        public MainWindow()
        {
            InitializeComponent();
            table.Columns.Add("Название");
            table.Columns.Add("Цена");
            table.Columns.Add("Количество");
            dataGrid1.ItemsSource = table.DefaultView;
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void Button_Click(object sender, RoutedEventArgs e) //Создание нового продукта
        {
            try
            {
                decimal priice = Convert.ToDecimal(PriceProduct.Text); //цена товара
                int count = Convert.ToInt32(CountProduct.Text); //количество товара
                if(priice < 0) //если ценик отрицательный то мы выдаем предупреждение пользователю
                {
                    MessageBox.Show("Такого ценика быть не может");
                    return;
                }
                if(count < 0) //если количество товара отрицательное то мы выдаем предупреждение пользователю
                {
                    MessageBox.Show("Слишком мало товара");
                    return;
                }
                if(NameProduct.Text.Length == 0) //если название продукта пустое то мы выдаем предупреждение пользователю
                {
                    MessageBox.Show("Пустая строка с названием товара");
                    return;
                }
                if(Magnit.FindByName(NameProduct.Text) != null) //если такое название уже есть мы выдаем предупреждение пользователю
                {
                    MessageBox.Show("Товар с таким именем уже есть");
                    return;
                }
                Magnit.CreateProduct(NameProduct.Text, priice, count); // Создает новый продукт
                table.Rows.Add(NameProduct.Text, priice, count); // Создает новый обьект ещё в  DataGrid чтобы показывать информацию о продуктах
            }
            catch
            {
                MessageBox.Show("Не тот тип данных");
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if(dataGrid1.SelectedIndex == -1)
            {
                MessageBox.Show("Ничего не выбрано");
                return;
            }
            foreach(var index in dataGrid1.SelectedItems)
            {
                
                var indexs = dataGrid1.Items.IndexOf(index);  //Дает индекс обьекта из таблицы
                Magnit.Sell(Magnit.Products.ElementAt(indexs).Key.Name); //обращение к методу которая продает товар обращаясь по индексу в Dictionary
                table.Rows[indexs][2] = Magnit.Products.ElementAt(indexs).Value;  //получаю количество товара
                Pribil.Content = Magnit.MoneyShop(Magnit.Products.ElementAt(indexs).Key,Pribil.Content.ToString()); //считается прибыль через метод (текущая прибыль + новая)

            }
            dataGrid1.SelectedIndex = -1;


        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            if (dataGrid1.SelectedIndex == -1)
            {
                MessageBox.Show("Ничего не выбрано");
                return;
            }
            for (var index = 0;index < dataGrid1.SelectedItems.Count;index++)
            {
                var indexs = dataGrid1.Items.IndexOf(dataGrid1.SelectedItems[index]);
                Magnit.Products.Remove(Magnit.Products.Keys.ElementAt(indexs));
                table.Rows.RemoveAt(indexs);

            }
            dataGrid1.SelectedIndex = -1;
        }

        private void Button_Click_3(object sender, RoutedEventArgs e)
        {
            if (dataGrid1.SelectedIndex == -1)
            {
                MessageBox.Show("Ничего не выбрано");
                return;
            }
            if (dataGrid1.SelectedItems.Count > 1)
            {
                MessageBox.Show("Для замены названия, цены и количество нужно выбрать только 1 продукт");
                return;
            }
            if (Magnit.FindByName(textNames.Text) != null)
            {
                MessageBox.Show("Такое имя уже есть");
                return;
            }
            Magnit.Products.ElementAt(dataGrid1.SelectedIndex).Key.Name = $"{textNames.Text}";
            table.Rows[dataGrid1.SelectedIndex][0] = $"{textNames.Text}";
            dataGrid1.SelectedIndex = -1;

        }

        private void Button_Click_4(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid1.SelectedIndex == -1)
                {
                    MessageBox.Show("Ничего не выбрано");
                    return;
                }
                if (dataGrid1.SelectedItems.Count > 1)
                {
                    MessageBox.Show("Для замены названия, цены и количество нужно выбрать только 1 продукт");
                    return;
                }
                Magnit.Products.ElementAt(dataGrid1.SelectedIndex).Key.Price = Convert.ToDecimal(priceName.Text);
                table.Rows[dataGrid1.SelectedIndex][1] = $"{priceName.Text}";
                dataGrid1.SelectedIndex = -1;
            }
            catch
            {
                MessageBox.Show("Не тот тип данных");
            }

        }

        private void Button_Click_5(object sender, RoutedEventArgs e)
        {
            try
            {
                if (dataGrid1.SelectedIndex == -1)
                {
                    MessageBox.Show("Ничего не выбрано");
                    return;
                }
                if (dataGrid1.SelectedItems.Count > 1)
                {
                    MessageBox.Show("Для замены названия, цены и количество нужно выбрать только 1 продукт");
                    return;
                }
                Magnit.Products[Magnit.Products.ElementAt(dataGrid1.SelectedIndex).Key] = Convert.ToInt32(countName.Text);
                table.Rows[dataGrid1.SelectedIndex][2] = $"{countName.Text}";
                dataGrid1.SelectedIndex = -1;
            }
            catch
            {
                MessageBox.Show("Не тот тип данных");
            }
        }
    }
}
