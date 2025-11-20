using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class AnalyticsForm : Form
    {
        private readonly AppDbContext _context;
        public AnalyticsForm()
        {
            InitializeComponent();
            _context = new AppDbContext();
            LoadAnalytics();

        }

        private void LoadAnalytics()
        {
            var sb = new StringBuilder();
            sb.AppendLine("🚛 АНАЛИТИКА ЛОГИСТИКИ");
            sb.AppendLine(new string('=', 50));

            
            var totalProjects = _context.Projects.Count();
            var totalTasks = _context.Tasks.Count();
            var completedTasks = _context.Tasks.Count(t => t.IsCompleted);
            var overdueTasks = _context.Tasks.Count(t => !t.IsCompleted && t.DueDate < DateTime.Today);

            sb.AppendLine($"Всего заказов: {totalProjects}");
          
            sb.AppendLine($"Завершено заказов: {completedTasks} ({(totalTasks > 0 ? (double)completedTasks / totalTasks * 100 : 0):F1}%)");
            sb.AppendLine($"Просрочено этапов: {overdueTasks}");
            sb.AppendLine();

            
            sb.AppendLine("📦 ТОП-5 КЛИЕНТОВ ПО КОЛИЧЕСТВУ ЗАКАЗОВ:");
            var topProjects = _context.Projects
                .Select(p => new
                {
                    p.Name,
                    TaskCount = p.Tasks.Count
                })
                .OrderByDescending(x => x.TaskCount)
                .Take(5)
                .ToList();

            foreach (var proj in topProjects)
            {
                sb.AppendLine($"- {proj.Name}: {proj.TaskCount} заказов");
            }
            sb.AppendLine();

            
            sb.AppendLine("⏰ Просроченные грузы (не завершены):"); 
            var overdueList = _context.Tasks
                .Where(t => !t.IsCompleted && t.DueDate < DateTime.Today)
                .Include(t => t.Project)
                .OrderBy(t => t.DueDate)
                .ToList();

            if (overdueList.Any())
            {
                foreach (var task in overdueList)
                {
                    sb.AppendLine($"- [{task.Project.Name}] {task.Title} (срок: {task.DueDate:dd.MM.yyyy})");
                }
            }
            else
            {
                sb.AppendLine("Нет просроченных грузов."); 
            }
            sb.AppendLine();

            
            var emptyProjects = _context.Projects
                .Where(p => p.Tasks.Count == 0)
                .ToList();

            if (emptyProjects.Any())
            {
                sb.AppendLine("📂 грузы без этапов:");
                foreach (var p in emptyProjects)
                {
                    sb.AppendLine($"- {p.Name}");
                }
            }

            txtResults.Text = sb.ToString();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAnalytics();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AnalyticsForm_Load(object sender, EventArgs e)
        {

        }
    }
}