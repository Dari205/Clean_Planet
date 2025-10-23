using demo.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demo
{
    public partial class Form1 : Form
    {
        private List<Partners> partners;
        private AppDbContext _context;
        public Form1()
        {
            InitializeComponent();
            try
            {
                _context = new AppDbContext();

                // Простая проверка для EF6
                var partnerCount = _context.Partners.Count();
                MessageBox.Show($"Подключение успешно! Партнеров в БД: {partnerCount}", "Успех");

                LoadPartnersSimple(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nПроверь:\n1. Запущен ли SQL Server\n2. Существует ли база CleanPlanet\n3. Есть ли таблица Partners",
                              "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartnersSimple()
        {
            try
            {
                _context = new AppDbContext();

                // САМЫЙ ПРОСТОЙ ЗАПРОС
                var partners = _context.Partners.ToList();
                DisplayPartners(partners);

                MessageBox.Show($"Успешно загружено партнеров: {partners.Count}", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}\n\nВнутренняя ошибка: {ex.InnerException?.Message}",
                              "Ошибка БД", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadPartners()
        {
            try
            {
                // Загружаем партнеров как в твоем коде
                partners = _context.Partners.ToList();
            }

            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayPartners(List<Partners> partnersToDisplay)
        {
            panel2.Controls.Clear();
            panel2.AutoScroll = true;

            int xPosition = 10; // начальная позиция X
            int yPosition = 10; // начальная позиция Y
            int cardWidth = 340;
            int cardHeight = 120;
            int horizontalSpacing = 20; // расстояние между карточками по горизонтали
            int verticalSpacing = 20; // расстояние между рядами

            for (int i = 0; i < partnersToDisplay.Count; i++)
            {
                var partnerCard = CreatePartnerCard(partnersToDisplay[i]);
                partnerCard.Location = new Point(xPosition, yPosition);
                panel2.Controls.Add(partnerCard);

                // Переходим к следующей позиции
                xPosition += cardWidth + horizontalSpacing;

                // Если карточка не помещается в ширину - переходим на новую строку
                if (xPosition + cardWidth > panel2.Width - 20)
                {
                    xPosition = 10;
                    yPosition += cardHeight + verticalSpacing;
                }
            }

            // Устанавливаем высоту panel2 чтобы была прокрутка если нужно
            panel2.Height = yPosition + cardHeight + 20;
        }
        private Panel CreatePartnerCard(Partners partner)
        {
            Panel card = new Panel();
            card.Size = new Size(340, 120);
            card.BackColor = Color.LightCyan;
            card.BorderStyle = BorderStyle.FixedSingle;
            card.Margin = new Padding(5);
            card.Cursor = Cursors.Hand;

            // Используем правильные названия свойств (snake_case)
            Label lblCompany = new Label();
            lblCompany.Text = $"{partner.partner_type} | {partner.name}";
            lblCompany.Location = new Point(10, 10);
            lblCompany.Size = new Size(250, 20);
            lblCompany.Font = new Font("Franklin Gothic", 9, FontStyle.Bold);

            Label lblDirector = new Label();
            lblDirector.Text = partner.director;
            lblDirector.Location = new Point(10, 30);
            lblDirector.Size = new Size(250, 20);

            Label lblPhone = new Label();
            lblPhone.Text = partner.phone;
            lblPhone.Location = new Point(10, 55);
            lblPhone.Size = new Size(250, 20);

            Label lblRating = new Label();
            lblRating.Text = $"Рейтинг: {partner.rating}";
            lblRating.Location = new Point(10, 80);
            lblRating.Size = new Size(120, 20);

            // Добавляем элементы на карточку
            card.Controls.Add(lblCompany);
            card.Controls.Add(lblDirector);
            card.Controls.Add(lblPhone);
            card.Controls.Add(lblRating);

            return card;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var editForm = new EditPartnerForm();
            if (editForm.ShowDialog() == DialogResult.OK)
            {
                LoadPartners();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            //if (dataGridViewPartners.CurrentRow?.DataBoundItem != null)
            //{
            //    var partnerId = (int)dataGridViewPartners.CurrentRow.Cells["Id"].Value;
            //    var editForm = new EditPartnerForm(partnerId);
            //    if (editForm.ShowDialog() == DialogResult.OK)
            //    {
            //        LoadPartners();
            //    }
            //}
            //else
            //{
            //    MessageBox.Show("Выберите партнера для редактирования", "Информация",
            //                  MessageBoxButtons.OK, MessageBoxIcon.Information);
            //}
        }


    }
}
