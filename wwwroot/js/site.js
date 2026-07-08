// Chart.js Professional Light Theme Config
Chart.defaults.color = '#9BA4BC';
Chart.defaults.font.family = "'Inter', sans-serif";
Chart.defaults.font.size = 12;

const categoryPalette = [
    '#E53E3E', '#276749', '#B45309', '#6D28D9', '#0F766E', '#1D4ED8', '#C2410C', '#9D174D', '#334155'
];

function initDashboardCharts(trendData, categoryData) {
    // Trend Chart (Line)
    const trendCtx = document.getElementById('trendChart').getContext('2d');
    new Chart(trendCtx, {
        type: 'line',
        data: {
            labels: trendData.map(d => d.Month),
            datasets: [{
                label: 'Spending',
                data: trendData.map(d => d.Total),
                borderColor: '#5B6EF5',
                backgroundColor: 'rgba(91, 110, 245, 0.05)',
                fill: true,
                tension: 0.4,
                borderWidth: 3,
                pointBackgroundColor: '#5B6EF5',
                pointBorderColor: '#fff',
                pointBorderWidth: 2,
                pointRadius: 5,
                pointHoverRadius: 7
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: {
                y: { 
                    beginAtZero: true, 
                    grid: { color: '#F0F3FA', drawBorder: false },
                    ticks: { callback: value => '₹' + value }
                },
                x: { grid: { display: false } }
            }
        }
    });

    // Category Chart (Doughnut)
    const catCtx = document.getElementById('categoryChart').getContext('2d');
    new Chart(catCtx, {
        type: 'doughnut',
        data: {
            labels: categoryData.map(d => d.Category),
            datasets: [{
                data: categoryData.map(d => d.Total),
                backgroundColor: categoryPalette,
                borderWidth: 4,
                borderColor: '#fff',
                hoverOffset: 12
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: {
                legend: { 
                    position: 'bottom', 
                    labels: { padding: 20, usePointStyle: true, font: { weight: '600' } } 
                }
            },
            cutout: '75%'
        }
    });
}

function initReportCharts(monthlyData) {
    const ctx = document.getElementById('monthlyReportChart').getContext('2d');
    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: monthlyData.map(d => d.Month),
            datasets: [{
                label: 'Monthly Spending',
                data: monthlyData.map(d => d.Total),
                backgroundColor: '#5B6EF5',
                borderRadius: 6,
                barThickness: 24,
                hoverBackgroundColor: '#4B5EE4'
            }]
        },
        options: {
            responsive: true,
            maintainAspectRatio: false,
            plugins: { legend: { display: false } },
            scales: {
                y: { 
                    beginAtZero: true, 
                    grid: { color: '#F0F3FA', drawBorder: false },
                    ticks: { callback: value => '₹' + value }
                },
                x: { grid: { display: false } }
            }
        }
    });
}

// Category Picker Logic
function selectCategory(category) {
    document.querySelectorAll('.cat-item').forEach(item => {
        item.classList.remove('selected');
    });
    const selectedItem = document.querySelector(`.cat-item[data-category="${category}"]`);
    if (selectedItem) {
        selectedItem.classList.add('selected');
    }
    document.getElementById('CategoryInput').value = category;
}
