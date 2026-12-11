
using System;
using System.Windows.Forms;
using LibraryApp.Entities;
using LibraryApp.Business;

namespace LibraryApp.UI
{
    public partial class Form1 : Form
    {
        LoanService service = new LoanService();

        public Form1()
        {
            InitializeComponent();

            btnBorrow.Click += btnBorrow_Click;
            btnReturn.Click += btnReturn_Click;

            dgvBooks.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvLoans.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvBooks.ReadOnly = true;
            dgvLoans.ReadOnly = true;

            dgvBooks.MultiSelect = false;
            dgvLoans.MultiSelect = false;

            LoadData();
        }

       
        private void LoadData()
        {
            try
            {
             
                dgvBooks.DataSource = null;
                dgvBooks.DataSource = service.GetBooks();

               
                cmbMember.DataSource = null;
                cmbMember.DataSource = service.GetMembers();
                cmbMember.DisplayMember = "FullName";
                cmbMember.ValueMember = "MemberId";
                cmbMember.SelectedIndex = -1;

             
                dgvLoans.DataSource = null;
                dgvLoans.DataSource = service.GetLoans();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvBooks.CurrentRow == null)
                {
                    MessageBox.Show("Kitab seçin!");
                    return;
                }

                if (cmbMember.SelectedIndex == -1)
                {
                    MessageBox.Show("Üzv seçin!");
                    return;
                }

                Book selectedBook =
                    dgvBooks.CurrentRow.DataBoundItem as Book;

                int bookId = selectedBook.BookId;

                int memberId =
                    Convert.ToInt32(cmbMember.SelectedValue);

                service.BorrowBook(bookId, memberId);

                MessageBox.Show(
                    "Kitab uğurla icarəyə verildi!");

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvLoans.CurrentRow == null)
                {
                    MessageBox.Show(
                        "Qaytarmaq üçün icarə seçin!");
                    return;
                }

                Loan selectedLoan =
                    dgvLoans.CurrentRow.DataBoundItem as Loan;

                if (selectedLoan.ReturnDate != null)
                {
                    MessageBox.Show(
                        "Bu kitab artıq qaytarılıb!");
                    return;
                }

                service.ReturnBook(selectedLoan.LoanId);

                MessageBox.Show(
                    "Kitab uğurla qaytarıldı!");

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvLoans_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
