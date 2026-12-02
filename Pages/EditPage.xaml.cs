using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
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

namespace WpfApp1.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        private readonly HttpClient _httpClient;
        private readonly Vacancy _originalVacancy;
        public Vacancy vacancy { get; set; }
        public EditPage(HttpClient client, Vacancy vacancy)
        {
            InitializeComponent();
            _httpClient = client;
            _originalVacancy = vacancy;

            this.vacancy = new Vacancy
            {
                Id = vacancy.Id,
                Title = vacancy.Title,
                Company = vacancy.Company,
                Salary = vacancy.Salary,
                City = vacancy.City,
                IsActive = vacancy.IsActive
            };

            DataContext = this.vacancy;

        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private async void AddButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(vacancy.Title))
            { MessageBox.Show("Введите название"); return; }
            if (string.IsNullOrWhiteSpace(vacancy.Company))
            { MessageBox.Show("Введите компанию"); return; }
            if (vacancy.Salary <= 0)
            { MessageBox.Show("Введите зарплату"); return; }
            if (string.IsNullOrWhiteSpace(vacancy.City))
            { MessageBox.Show("Введите город"); return; }

            var changes = new Dictionary<string, object>();

            if (vacancy.Title != _originalVacancy.Title)
                changes["title"] = vacancy.Title;

            if (vacancy.Company != _originalVacancy.Company)
                changes["company"] = vacancy.Company;

            if (vacancy.Salary != _originalVacancy.Salary)
                changes["salary"] = vacancy.Salary;

            if (vacancy.City != _originalVacancy.City)
                changes["city"] = vacancy.City;

            if (vacancy.IsActive != _originalVacancy.IsActive)
                changes["isActive"] = vacancy.IsActive;
            if (changes.Count == 0)
            {
                MessageBox.Show("Вы ничего не изменили");
                return;
            }

            try
            {
                HttpResponseMessage response;
                string url = $"api/v1/Vacancies/{vacancy.Id}";
                if (changes.Count == 5)
                {
                    response = await _httpClient.PutAsJsonAsync(url, vacancy);
                } else
                {
                    response = await _httpClient.PatchAsJsonAsync(url, changes);
                }
                response.EnsureSuccessStatusCode();
                MessageBox.Show("Вакансия успешно изменена!");
                NavigationService.GoBack();
            } 
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }
    }
}
