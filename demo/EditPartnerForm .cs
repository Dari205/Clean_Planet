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
    public partial class EditPartnerForm : Form
    {
        private AppDbContext _context;
        private Partners _partner;
        private int? _partnerId;
        public EditPartnerForm(int? _partnerId = null)
        {
            InitializeComponent();
            _context = new AppDbContext();

            comboBoxType.Items.AddRange(new[] { "ИП", "ООО", "ЗАО" });

            if (_partnerId.HasValue)
            {
                _partner = _context.Partners.Find(_partnerId.Value);
                LoadPartnerData();
            }
            else
            {
                _partner = new Partners();
            }
        }

        private bool ValidateData()
        {
            // Простая валидация
            if (string.IsNullOrWhiteSpace(textBoxName.Text))
            {
                MessageBox.Show("Введите наименование партнера", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(comboBoxType.Text))
            {
                MessageBox.Show("Выберите тип партнера", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxDirector.Text))
            {
                MessageBox.Show("Введите ФИО руководителя", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            // Проверка рейтинга
            if (numericRating.Value < 0)
            {
                MessageBox.Show("Рейтинг не может быть отрицательным", "Ошибка",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void LoadPartnerData()
        {
            textBoxName.Text = _partner.name;
            comboBoxType.Text = _partner.partner_type;
            textBoxDirector.Text = _partner.director;
            textBoxEmail.Text = _partner.email;
            textBoxPhone.Text = _partner.phone;
            textBoxAddress.Text = _partner.address;
            textBoxINN.Text = _partner.inn;
            numericRating.Value = _partner.rating;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (ValidateData())
            {
                _partner.name = textBoxName.Text;
                _partner.partner_type = comboBoxType.Text;
                _partner.director = textBoxDirector.Text;
                _partner.email = textBoxEmail.Text;
                _partner.phone = textBoxPhone.Text;
                _partner.address = textBoxAddress.Text;
                _partner.inn = textBoxINN.Text;
                _partner.rating = (int)numericRating.Value;

                if (_partner.id == 0)
                    _context.Partners.Add(_partner);

                _context.SaveChanges();
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
