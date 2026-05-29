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

namespace практика_10
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private int priceMargarita = 450;
        private int pricePeperon = 570;
        private int priceHawaii = 550;
        private int priceCola = 100;
        private int priceJuice = 70;
        private int priceWater = 50;
        private int priceCheese = 40;
        private int priceBacon = 100;
        private int priceOlive = 100;
        private int priceMushroom = 80;
        private int deliveryPrice = 150;

        public MainWindow()
        {
            InitializeComponent();
        }
        //получаем цену выбранной пиццы
        private int GetPizzaPrice()
        {
            if (MargaritaRbtn.IsChecked == true)
                return priceMargarita;
            if (PeperoniRbtn.IsChecked == true)
                return pricePeperon;
            else
                return priceHawaii;
        }

        //получаем название выбранной пиццы
        private string GetPizzaName()
        {
            if (MargaritaRbtn.IsChecked == true)
                return "Маргарита";
            if (PeperoniRbtn.IsChecked == true)
                return "Пепперони";
            else
                return "Гавайская";
        }

        //получаю количество
        private int GetQuantity()
        {
            if (int.TryParse(QuantityTb.Text, out int quantity))
                return quantity;
            return 1;
        }

        //получаю цену напитка
        private int GetDrinkPrice()
        {
            if (DrinkChbx.IsChecked != true)
                return 0;
            if (ColaRbtn.IsChecked == true)
                return priceCola;
            if (JuiceRbtn.IsChecked == true)
                return priceJuice;
            else
                return priceWater;
        }

        //получаю название напитка 
        private string GetDrinkName()
        {
            if (DrinkChbx.IsChecked != true)
                return "не выбран";
            if (ColaRbtn.IsChecked == true)
                return "Кола";
            if (JuiceRbtn.IsChecked == true)
                return "Сок";
            else
                return "Вода";
        }

        //получаю цену ингредиентов
        private int GetIngredientsPrice()
        {
            if (DopChbx.IsChecked != true)
                return 0;

            int total = 0;
            if (CheezeRbtn.IsChecked == true)
                total += priceCheese;
            if (BeckonRbtn.IsChecked == true)
                total += priceBacon;
            if (OliveRbtn.IsChecked == true)
                total += priceOlive;
            if (GribRbtn.IsChecked == true)
                total += priceMushroom;

            return total;
        }

        //получаю список ингредиентов для заказа
        private string GetIngredientsName()
        {
            if (DopChbx.IsChecked != true)
                return "не добавлены";

            string ingredients = "";
            if (CheezeRbtn.IsChecked == true)
                ingredients += "Сыр, ";
            if (BeckonRbtn.IsChecked == true)
                ingredients += "Бекон, ";
            if (OliveRbtn.IsChecked == true)
                ingredients += "Оливки, ";
            if (GribRbtn.IsChecked == true)
                ingredients += "Грибы, ";

            else
                ingredients = "не добавлены";

            return ingredients;
        }

        //получаю цену доставки
        private int GetDeliveryPrice()
        {
            if (CourierRbtn.IsChecked == true)
                return deliveryPrice;
            return 0;
        }

        //получаю способ доставки
        private string GetDeliveryName()
        {
            if (YouRbtn.IsChecked == true)
                return "Самовывоз";
            else
                return "Доставка";
        }

        //получаю скидку по промокоду
        private double GetDiscount()
        {
            if (PromoCodeTb.Text == "ЛюблюПиццу")
                return 0.9; // скидка 10%
            return 1.0;
        }

        private void UpdateTotal()
        {
            int pizzaPrice = GetPizzaPrice();
            int quantity = GetQuantity();
            int drinkPrice = GetDrinkPrice();
            int ingredientsPrice = GetIngredientsPrice();
            int deliveryPrice = GetDeliveryPrice();
            int onePizzaTotal = pizzaPrice + ingredientsPrice;
            int totalWithQuantity = onePizzaTotal * quantity;
            int totalBeforeDiscount = totalWithQuantity + drinkPrice + deliveryPrice;
            int total = (int)(totalBeforeDiscount * GetDiscount());

            TotalTl.Text = $"ИТОГО: {total} руб.";
        }

        private void AnyParameter_Changed(object sender, RoutedEventArgs e)
        {
            UpdateTotal();
        }

        private void MinusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity > 1)
            {
                QuantityTb.Text = (quantity - 1).ToString();
                UpdateTotal();
            }
        }

        private void PlusBtn_Click(object sender, RoutedEventArgs e)
        {
            int quantity = GetQuantity();
            if (quantity < 10)
            {
                QuantityTb.Text = (quantity + 1).ToString();
                UpdateTotal();
            }
        }

        private void DrinkChbx_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = DrinkChbx.IsChecked == true;
            DrinkPanel.IsEnabled = isEnabled;
            UpdateTotal();
        }

        private void DopBox_Click(object sender, RoutedEventArgs e)
        {
            bool isEnabled = DopChbx.IsChecked == true;
            DopPanel.IsEnabled = isEnabled;
            UpdateTotal();
        }

        private void PromoCode_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateTotal();
        }

        private void Orderbth_Click(object sender, RoutedEventArgs e)
        {
            string pizzaName = GetPizzaName();
            int quantity = GetQuantity();
            string drinkName = GetDrinkName();
            string ingredientsName = GetIngredientsName();
            string deliveryName = GetDeliveryName();
            int pizzaPrice = GetPizzaPrice();
            int ingredientsPrice = GetIngredientsPrice();
            int drinkPrice = GetDrinkPrice();
            int deliveryPrice = GetDeliveryPrice();
            int onePizzaTotal = pizzaPrice + ingredientsPrice;
            int totalWithQuantity = onePizzaTotal * quantity;
            int totalBeforeDiscount = totalWithQuantity + drinkPrice + deliveryPrice;
            int total = Convert.ToInt32(totalBeforeDiscount * GetDiscount());

            string discountText = "";
            if (GetDiscount() < 1.0)
                discountText = "\nСКИДКА 10% ПРИМЕНЕНА!";

            string message = "ВАШ ЗАКАЗ:\n" +
                $"Пицца: {pizzaName}\n" +
                $"Количество: {quantity} шт\n" +
                $"Ингредиенты: {ingredientsName}\n" +
                $"Напиток: {drinkName}\n" +
                $"Доставка: {deliveryName}\n" +
                $"Сумма: {total} руб.{discountText}\n\n" +
                "СПАСИБО ЗА ЗАКАЗ!";

            MessageBox.Show(message, "Заказ оформлен", MessageBoxButton.OK, MessageBoxImage.Information);
            ResetAll();
        }

        private void Reserbtn_Click(object sender, RoutedEventArgs e)
        {
            ResetAll();
        }

        private void ResetAll()
        {
            MargaritaRbtn.IsChecked = true;
            QuantityTb.Text = "1";
            DopChbx.IsChecked = false;
            DopPanel.IsEnabled = false;
            CheezeRbtn.IsChecked = false;
            BeckonRbtn.IsChecked = false;
            OliveRbtn.IsChecked = false;
            GribRbtn.IsChecked = false;
            DrinkChbx.IsChecked = false;
            DrinkPanel.IsEnabled = false;
            ColaRbtn.IsChecked = true;
            YouRbtn.IsChecked = true;
            PromoCodeTb.Text = "";
            UpdateTotal();
        }
    }
}

