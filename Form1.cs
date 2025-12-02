///////////////////////////////
//  Author: Blake White
//  Date:   20251020
//  Email:  bwhite47@students.solano.edu
//  Desc:   I will create a finance tracker that is able to create, track and analyze their montly expenses. It will be able to add and track transactions and show summary data including categorical and total expenses.
//          It will finally save the monthly transactions and data into a JSON file that will save transactions for reloading or when returning to a month to reanalyze your finances.
//  HC:     I will conduct myself with honor and integrity at all times.
//  AI:     Used AI to help understand the JSON serialization and deserialization process in lines 64-72 and 80-87. Also used AI to help understand how to add transaction data to the grid view in lines 135-142.
///////////////////////////////
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.Json;
using System.Runtime.Remoting.Metadata.W3cXsd2001;
using System.Runtime.CompilerServices;
using System.IO;
using System.Runtime.InteropServices;

namespace BWSemesterProjectFinanceTracker {

    public partial class Form1 : Form {
        List<Transaction> transactionList;
        int SetYear = 0;        //Sets program wide variables
        int SetMonth = 0;
        bool ToggleChartView = false;
        public Form1() {
            InitializeComponent();
            cboType.Items.Add("Income");
            cboType.Items.Add("Spending");
            cboCategory.Items.Add("Paycheck");
            cboCategory.Items.Add("Investments");
            cboCategory.Items.Add("Bills/Utilties");    // Adds all options for the lists
            cboCategory.Items.Add("Food");
            cboCategory.Items.Add("Gas");
            cboCategory.Items.Add("Fun");
            cboCategory.Items.Add("Other");

            SetYear = DateTime.Now.Year;
            SetMonth = DateTime.Now.Month;  // Initiallizes when opening to set the date to current time.
            transactionList = new List<Transaction>();
            


            LoadPreviousTransactions(); // If there is any transactions saved for that current month, those transactions will now be added to the new list made when initializing.


        }
        private string SetFilePath(int year, int month) {
            string SaveFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "FinanceTrackerProject");

            if (!Directory.Exists(SaveFolder)) {
                Directory.CreateDirectory(SaveFolder);      //Sets the folder path to look for any saved transaction data in My Documents. If a folder path does not already exist it will create one.
            }

            string SaveFile = Path.Combine(SaveFolder, $"Transaction Data_{year}_{month}.json");
            return SaveFile;
        }
        private void LoadPreviousTransactions() {
            string LoadFile = SetFilePath(SetYear, SetMonth);

            if (File.Exists(LoadFile)) {
                string ReadFile = File.ReadAllText(LoadFile);
                transactionList = JsonSerializer.Deserialize<List<Transaction>>(ReadFile);
            }                   //Loads any previous transactions from a JSON file if it exists for that month by deserializing the transaction data from json back into the transaction list.
            else {
                transactionList = new List<Transaction>();
            }

            RefreshTransactionGrid();
            SummaryBoxUpdate(); //this refreshes the screen with all of the loaded transactional data
            RefreshCategorySpending();
        }
        private void SaveTransaction() {
            string MakeFile = SetFilePath(SetYear, SetMonth);

            var JsonOptions = new JsonSerializerOptions {
                WriteIndented = true,
            };
            //This occurs when the add transaction button is clicked. It will serialize the data from the transaction into json format then save it to the months transaction file. 
            string WriteFile = JsonSerializer.Serialize(transactionList, JsonOptions);
            File.WriteAllText(MakeFile, WriteFile);
        }
        private void monthCalandar_DateChanged(object sender, DateRangeEventArgs e) {
            SetYear = monthCalandar.SelectionStart.Year;
            SetMonth = monthCalandar.SelectionStart.Month;  //Whenever the month is changed within the calendar it will set the year and month to what is selected to create either a new transaction file or load previous months transactions
            LoadPreviousTransactions();
        }
        private void btnAdd_Click(object sender, EventArgs e) {

            if (cboType == null || txtTotal == null) {
                MessageBox.Show("ERROR: Please input a category and enter a valid total");
                return;
            }                           //Error handling for not correctly adding a transaction.
            if (!decimal.TryParse(txtTotal.Text, out decimal Total)) {
                MessageBox.Show("ERROR: Please enter a positive total for your transaction");
                return;
            }
             
            Transaction transaction = new Transaction {
                Date = datePick.Value,
                Type = cboType.SelectedItem.ToString(),
                Category = cboCategory.Text,
                Details = txtDetails.Text,
                Total = Total
            };//Adds currently entered data to the variables within the transaction class. Saves the transaction to your json file then clears input boxes and refreshes screen with new transaction.
            SaveTransaction();
            txtDetails.Clear();
            txtTotal.Clear();
            RefreshTransactionGrid();
            SummaryBoxUpdate();
            RefreshCategorySpending();
        }
        private void gvTransactions_KeyDown(object sender, KeyEventArgs e) {
            if (e.KeyCode == Keys.Back && gvTransactions.SelectedRows.Count > 0) {
                int TransactionIndex = (int)gvTransactions.SelectedRows[0].Cells["TransactionIndex"].Value;
                transactionList.RemoveAt(TransactionIndex);
                SaveTransaction();  //Deletes the selected transaction you are hovering over within the transaction grid when backspace is pressed. This then updates the json file and refreshes the screen removing the transaction.
                MessageBox.Show("Transaction Deleted");
                RefreshTransactionGrid();
                SummaryBoxUpdate();
                RefreshCategorySpending();
            }
        }


        private void RefreshTransactionGrid() {
            gvTransactions.DataSource = null;

            var SortedTransactions = transactionList.OrderByDescending(transaction => transaction.Date).Select((transaction, index) => new {
                Date = transaction.Date.ToShortDateString(),
                transaction.Type,
                transaction.Category,
                transaction.Details,   //Creates a new transaction list that is copied from the main transaction list now sorted by descending order.
                total = transaction.Total.ToString(),
                TransactionIndex = transactionList.IndexOf(transaction) //We also create an index to keep track of the indexed position of each transaction for deletion if needed.
            }).ToList();

            gvTransactions.DataSource = SortedTransactions; //This sets the datasourse of our transaction grid.
            gvTransactions.Columns["TransactionIndex"].Visible = false; //This hides the transactions index from being seen in the grid to look prettier.
        }

        private void SummaryBoxUpdate() {
            decimal MonthlyIncome = transactionList.Where(transaction => transaction.Type == "Income").Sum(transaction => transaction.Total);
            lblMonthlyIncome.Text = $"Total Income: {MonthlyIncome}";
            decimal MonthlySpending = transactionList.Where(transaction => transaction.Type == "Spending").Sum(transaction => transaction.Total);
            lblMonthlySpending.Text = $"Total Spending: {MonthlySpending}";
            decimal MonthlyBalance = MonthlyIncome - MonthlySpending;
            lblMonthlyBalance.Text = $"Total Balance: {MonthlyBalance}"; //Gives a monthly summary of income, spending, and total balance.

            if (MonthlyBalance < 0) {
                lblMonthlyBalance.ForeColor = Color.Red;
            }               //Changes the color of the monthly balance depending on if you are spending more than you make.
            else {
                lblMonthlyBalance.ForeColor = Color.Green;
            }
        }

        private void RefreshCategorySpending() {
            lstCategorySpending.Items.Clear();
            var TotalCategorySpending = transactionList.Where(transcation => transcation.Type == "Spending").GroupBy(transaction => transaction.Category).Select(category => new {
                Category = category.Key, //Takes the transaction list and grouped by each category. This then creates a sum of each category's total to be displayed within the category analysis list or pie chart.
                Total = category.Sum(transaction => transaction.Total)
            }).OrderByDescending(x => x.Total).ToList();

            var PieChartCategory = chartCategoryAnalysis.Series["Category Spending"];
            PieChartCategory.Points.Clear();
            foreach (var item in TotalCategorySpending) {
                PieChartCategory.Points.AddXY(item.Category, item.Total);
            } //This adds the data from the category spending summary into the pie chart.
            foreach (var item in TotalCategorySpending) {
                lstCategorySpending.Items.Add($"{item.Category}: ${item.Total}");
            }
            if (TotalCategorySpending.Count == 0) {
                lstCategorySpending.Items.Add("No Transactions Added");
            }
        }

        private void btnPie_Click(object sender, EventArgs e) {
            ToggleChartView = !ToggleChartView;
            if (ToggleChartView) {
                lstCategorySpending.Visible = true;
                chartCategoryAnalysis.Visible = false;
            } //This takes the global boolean to create a toggle between the pie chart and category spending list to save space and give options for category analysis.
            else {
                lstCategorySpending.Visible = false;
                chartCategoryAnalysis.Visible = true;
            }
            RefreshCategorySpending();
        }
    }
    public class Transaction {
        public DateTime Date { get; set; }
        public string Type { get; set; }    //This transaction class holds the variables for each new transaction and gets the transactional data to be used to serialize and deserialize within the json file.
        public string Category { get; set; }
        public string Details { get; set; }
        public decimal Total { get; set; }
    }
}
