using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Demo2025
{
    /// <summary>
    /// Логика взаимодействия для PartnersPage.xaml
    /// </summary>
    public partial class PartnersPage : Page
    {
        private List<PartnerCardViewModel> _allPartners;

        public PartnersPage()
        {
            InitializeComponent();
            LoadPartners();
        }


        private void LoadPartners()
        {
            try
            {

                var context = Entities.GetContext();

                _allPartners = (from p in context.Partners
                                join tp in context.TypePartners
                                on p.TypePartners equals tp.ID
                                orderby p.Rating descending, p.NamePartner
                                select new PartnerCardViewModel
                                {
                                    ID = p.ID,
                                    NamePartner = p.NamePartner,
                                    Director = p.Director,
                                    Email = p.Email,
                                    Phone = p.Phone,
                                    Adress = p.Adress,
                                    INN = p.INN,
                                    Rating = p.Rating,
                                    TypePartnerName = tp.TypePartners1 
                                }).ToList();


                itemsControl.ItemsSource = _allPartners;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}");

            }
        }

    }

    
    public class PartnerCardViewModel
    {
        public byte ID { get; set; }
        public string NamePartner { get; set; }
        public string Director { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Adress { get; set; }
        public long INN { get; set; }
        public byte Rating { get; set; }
        public string TypePartnerName { get; set; }
    }
}