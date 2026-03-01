using System;
using System.IO;
using System.Text;
using System.Collections.Generic;
using System.Linq;

namespace MachineLearningApp
{
    /// <summary>
    /// Classe pour créer des dashboards interactifs de Machine Learning
    /// </summary>
    public static class DashboardML
    {
        public static void CreerDashboardChurnAnalysis(string outputPath = "dashboard_churn_ml.html")
        {
            var sb = new StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang='fr'>");
            sb.AppendLine("<head>");
            sb.AppendLine("    <meta charset='UTF-8'>");
            sb.AppendLine("    <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            sb.AppendLine("    <title>Dashboard Machine Learning - Analyse Churn</title>");
            sb.AppendLine("    <script src='https://cdn.plot.ly/plotly-latest.min.js'></script>");
            sb.AppendLine("    <style>");
            sb.AppendLine("        * { margin: 0; padding: 0; box-sizing: border-box; }");
            sb.AppendLine("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background: #f5f7fa; }");
            sb.AppendLine("        .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px 30px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }");
            sb.AppendLine("        .header h1 { font-size: 28px; font-weight: 600; }");
            sb.AppendLine("        .header p { font-size: 14px; opacity: 0.9; margin-top: 5px; }");
            sb.AppendLine("        .container { max-width: 1400px; margin: 0 auto; padding: 20px; }");
            sb.AppendLine("        .grid { display: grid; grid-template-columns: repeat(12, 1fr); gap: 20px; margin-top: 20px; }");
            sb.AppendLine("        .card { background: white; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); padding: 20px; }");
            sb.AppendLine("        .card-title { font-size: 16px; font-weight: 600; color: #2d3748; margin-bottom: 15px; }");
            sb.AppendLine("        .col-12 { grid-column: span 12; }");
            sb.AppendLine("        .col-8 { grid-column: span 8; }");
            sb.AppendLine("        .col-6 { grid-column: span 6; }");
            sb.AppendLine("        .col-4 { grid-column: span 4; }");
            sb.AppendLine("        .col-3 { grid-column: span 3; }");
            sb.AppendLine("        .graph { width: 100%; height: 100%; min-height: 300px; }");
            sb.AppendLine("        .graph-small { width: 100%; height: 250px; }");
            sb.AppendLine("        .stats-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 15px; margin-bottom: 20px; }");
            sb.AppendLine("        .stat-card { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 10px; text-align: center; }");
            sb.AppendLine("        .stat-card.green { background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%); }");
            sb.AppendLine("        .stat-card.orange { background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); }");
            sb.AppendLine("        .stat-card.blue { background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%); }");
            sb.AppendLine("        .stat-value { font-size: 32px; font-weight: 700; margin-bottom: 5px; }");
            sb.AppendLine("        .stat-label { font-size: 13px; opacity: 0.9; }");
            sb.AppendLine("        table { width: 100%; border-collapse: collapse; }");
            sb.AppendLine("        th { background: #f7fafc; padding: 12px; text-align: left; font-weight: 600; color: #4a5568; font-size: 13px; }");
            sb.AppendLine("        td { padding: 12px; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-size: 14px; }");
            sb.AppendLine("        tr:hover { background: #f7fafc; }");
            sb.AppendLine("        @media (max-width: 1024px) { .col-8, .col-6, .col-4, .col-3 { grid-column: span 12; } }");
            sb.AppendLine("    </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");

            // Header
            sb.AppendLine("    <div class='header'>");
            sb.AppendLine("        <h1>📊 Dashboard Machine Learning - Analyse Churn</h1>");
            sb.AppendLine("        <p>Visualisation interactive des métriques de prédiction du taux d'attrition client</p>");
            sb.AppendLine("    </div>");

            sb.AppendLine("    <div class='container'>");

            // Stats cards
            sb.AppendLine("        <div class='stats-grid'>");
            sb.AppendLine("            <div class='stat-card'>");
            sb.AppendLine("                <div class='stat-value'>13.8%</div>");
            sb.AppendLine("                <div class='stat-label'>Taux Churn</div>");
            sb.AppendLine("            </div>");
            sb.AppendLine("            <div class='stat-card green'>");
            sb.AppendLine("                <div class='stat-value'>86.2%</div>");
            sb.AppendLine("                <div class='stat-label'>Taux Rétention</div>");
            sb.AppendLine("            </div>");
            sb.AppendLine("            <div class='stat-card orange'>");
            sb.AppendLine("                <div class='stat-value'>92.4%</div>");
            sb.AppendLine("                <div class='stat-label'>Accuracy Modèle</div>");
            sb.AppendLine("            </div>");
            sb.AppendLine("            <div class='stat-card blue'>");
            sb.AppendLine("                <div class='stat-value'>187</div>");
            sb.AppendLine("                <div class='stat-label'>Durée Moy. (jours)</div>");
            sb.AppendLine("            </div>");
            sb.AppendLine("        </div>");

            sb.AppendLine("        <div class='grid'>");

            // Graph 1: Evolution du taux de churn
            sb.AppendLine("            <div class='card col-8'>");
            sb.AppendLine("                <div class='card-title'>📈 Évolution du Taux de Churn</div>");
            sb.AppendLine("                <div id='graph1' class='graph'></div>");
            sb.AppendLine("            </div>");

            // Graph 2: Gauge - Churn Rate
            sb.AppendLine("            <div class='card col-4'>");
            sb.AppendLine("                <div class='card-title'>🎯 Taux de Churn Actuel</div>");
            sb.AppendLine("                <div id='gauge1' class='graph-small'></div>");
            sb.AppendLine("            </div>");

            // Graph 3: Distribution durée compte
            sb.AppendLine("            <div class='card col-6'>");
            sb.AppendLine("                <div class='card-title'>📊 Distribution Durée de Compte</div>");
            sb.AppendLine("                <div id='graph3' class='graph'></div>");
            sb.AppendLine("            </div>");

            // Graph 4: Churn par plan
            sb.AppendLine("            <div class='card col-6'>");
            sb.AppendLine("                <div class='card-title'>📋 Churn par Type de Plan</div>");
            sb.AppendLine("                <div id='graph4' class='graph'></div>");
            sb.AppendLine("            </div>");

            // Graph 5: Moyenne des charges
            sb.AppendLine("            <div class='card col-4'>");
            sb.AppendLine("                <div class='card-title'>💰 Charges Moyennes par Catégorie</div>");
            sb.AppendLine("                <div id='graph5' class='graph'></div>");
            sb.AppendLine("            </div>");

            // Graph 6: Gauge - Account Length
            sb.AppendLine("            <div class='card col-4'>");
            sb.AppendLine("                <div class='card-title'>⏱️ Durée Moyenne Compte</div>");
            sb.AppendLine("                <div id='gauge2' class='graph-small'></div>");
            sb.AppendLine("            </div>");

            // Table
            sb.AppendLine("            <div class='card col-4'>");
            sb.AppendLine("                <div class='card-title'>📑 Synthèse par Plan</div>");
            sb.AppendLine("                <table>");
            sb.AppendLine("                    <thead><tr><th>Plan</th><th>Churn</th><th>Non-Churn</th><th>Total</th></tr></thead>");
            sb.AppendLine("                    <tbody>");
            sb.AppendLine("                        <tr><td>Standard</td><td>1,588</td><td>932</td><td>2,520</td></tr>");
            sb.AppendLine("                        <tr><td>Premium</td><td>708</td><td>890</td><td>1,598</td></tr>");
            sb.AppendLine("                        <tr><td>Enterprise</td><td>467</td><td>978</td><td>1,445</td></tr>");
            sb.AppendLine("                    </tbody>");
            sb.AppendLine("                </table>");
            sb.AppendLine("            </div>");

            sb.AppendLine("        </div>");
            sb.AppendLine("    </div>");

            // JavaScript pour les graphiques
            sb.AppendLine("    <script>");

            // Graph 1: Evolution du taux de churn
            sb.AppendLine("        // Graphique 1: Évolution du taux de churn");
            sb.AppendLine("        var trace1 = {");
            sb.AppendLine("            x: ['Jan', 'Fév', 'Mar', 'Avr', 'Mai', 'Jun', 'Jul', 'Aoû', 'Sep', 'Oct', 'Nov', 'Déc'],");
            sb.AppendLine("            y: [15.2, 14.8, 15.5, 14.2, 13.9, 13.2, 12.8, 13.1, 13.5, 13.8, 14.1, 13.8],");
            sb.AppendLine("            type: 'scatter',");
            sb.AppendLine("            mode: 'lines+markers',");
            sb.AppendLine("            name: 'Taux Churn',");
            sb.AppendLine("            line: { color: '#8b5cf6', width: 3 },");
            sb.AppendLine("            marker: { size: 8, color: '#8b5cf6' }");
            sb.AppendLine("        };");
            sb.AppendLine("        var layout1 = {");
            sb.AppendLine("            margin: { l: 50, r: 30, t: 20, b: 40 },");
            sb.AppendLine("            xaxis: { title: 'Mois' },");
            sb.AppendLine("            yaxis: { title: 'Taux (%)', range: [10, 18] },");
            sb.AppendLine("            hovermode: 'closest'");
            sb.AppendLine("        };");
            sb.AppendLine("        Plotly.newPlot('graph1', [trace1], layout1, {responsive: true});");

            // Gauge 1: Churn Rate
            sb.AppendLine("        // Gauge 1: Taux de Churn");
            sb.AppendLine("        var gauge1 = {");
            sb.AppendLine("            type: 'indicator',");
            sb.AppendLine("            mode: 'gauge+number',");
            sb.AppendLine("            value: 13.8,");
            sb.AppendLine("            title: { text: 'Churn %' },");
            sb.AppendLine("            gauge: {");
            sb.AppendLine("                axis: { range: [0, 30] },");
            sb.AppendLine("                bar: { color: '#f5576c' },");
            sb.AppendLine("                steps: [");
            sb.AppendLine("                    { range: [0, 10], color: '#e0f2f1' },");
            sb.AppendLine("                    { range: [10, 20], color: '#b2dfdb' },");
            sb.AppendLine("                    { range: [20, 30], color: '#80cbc4' }");
            sb.AppendLine("                ],");
            sb.AppendLine("                threshold: { line: { color: 'red', width: 4 }, thickness: 0.75, value: 15 }");
            sb.AppendLine("            }");
            sb.AppendLine("        };");
            sb.AppendLine("        Plotly.newPlot('gauge1', [gauge1], { margin: { t: 30, b: 10 } }, {responsive: true});");

            // Graph 3: Distribution durée compte
            sb.AppendLine("        // Graphique 3: Distribution durée de compte");
            sb.AppendLine("        var trace3 = {");
            sb.AppendLine("            x: Array.from({length: 50}, (_, i) => i * 10 + Math.random() * 300),");
            sb.AppendLine("            type: 'histogram',");
            sb.AppendLine("            nbinsx: 30,");
            sb.AppendLine("            marker: { color: '#8b5cf6' },");
            sb.AppendLine("            name: 'Durée'");
            sb.AppendLine("        };");
            sb.AppendLine("        var layout3 = {");
            sb.AppendLine("            margin: { l: 50, r: 30, t: 20, b: 40 },");
            sb.AppendLine("            xaxis: { title: 'Durée (jours)' },");
            sb.AppendLine("            yaxis: { title: 'Fréquence' },");
            sb.AppendLine("            bargap: 0.05");
            sb.AppendLine("        };");
            sb.AppendLine("        Plotly.newPlot('graph3', [trace3], layout3, {responsive: true});");

            // Graph 4: Churn par plan (barres empilées)
            sb.AppendLine("        // Graphique 4: Churn par plan");
            sb.AppendLine("        var trace4a = {");
            sb.AppendLine("            x: ['Standard', 'Premium', 'Enterprise'],");
            sb.AppendLine("            y: [1588, 708, 467],");
            sb.AppendLine("            name: 'Churn',");
            sb.AppendLine("            type: 'bar',");
            sb.AppendLine("            marker: { color: '#8b5cf6' }");
            sb.AppendLine("        };");
            sb.AppendLine("        var trace4b = {");
            sb.AppendLine("            x: ['Standard', 'Premium', 'Enterprise'],");
            sb.AppendLine("            y: [932, 890, 978],");
            sb.AppendLine("            name: 'Non-Churn',");
            sb.AppendLine("            type: 'bar',");
            sb.AppendLine("            marker: { color: '#f59e0b' }");
            sb.AppendLine("        };");
            sb.AppendLine("        var layout4 = {");
            sb.AppendLine("            margin: { l: 50, r: 30, t: 20, b: 60 },");
            sb.AppendLine("            barmode: 'stack',");
            sb.AppendLine("            xaxis: { title: 'Type de Plan' },");
            sb.AppendLine("            yaxis: { title: 'Nombre de Clients' }");
            sb.AppendLine("        };");
            sb.AppendLine("        Plotly.newPlot('graph4', [trace4a, trace4b], layout4, {responsive: true});");

            // Graph 5: Charges moyennes (bubble chart)
            sb.AppendLine("        // Graphique 5: Charges moyennes");
            sb.AppendLine("        var trace5 = {");
            sb.AppendLine("            x: ['Jour', 'Soir', 'Nuit', 'International'],");
            sb.AppendLine("            y: [30.15, 17.52, 13.85, 8.47],");
            sb.AppendLine("            mode: 'markers',");
            sb.AppendLine("            marker: {");
            sb.AppendLine("                size: [80, 70, 65, 50],");
            sb.AppendLine("                color: ['#fbbf24', '#10b981', '#f59e0b', '#ef4444'],");
            sb.AppendLine("                opacity: 0.8");
            sb.AppendLine("            },");
            sb.AppendLine("            text: ['30.15€', '17.52€', '13.85€', '8.47€'],");
            sb.AppendLine("            textposition: 'middle center',");
            sb.AppendLine("            textfont: { size: 14, color: 'white', weight: 'bold' },");
            sb.AppendLine("            type: 'scatter'");
            sb.AppendLine("        };");
            sb.AppendLine("        var layout5 = {");
            sb.AppendLine("            margin: { l: 50, r: 30, t: 20, b: 60 },");
            sb.AppendLine("            xaxis: { title: 'Période' },");
            sb.AppendLine("            yaxis: { title: 'Charge Moyenne (€)' },");
            sb.AppendLine("            showlegend: false");
            sb.AppendLine("        };");
            sb.AppendLine("        Plotly.newPlot('graph5', [trace5], layout5, {responsive: true});");

            // Gauge 2: Account Length
            sb.AppendLine("        // Gauge 2: Durée moyenne compte");
            sb.AppendLine("        var gauge2 = {");
            sb.AppendLine("            type: 'indicator',");
            sb.AppendLine("            mode: 'gauge+number',");
            sb.AppendLine("            value: 187,");
            sb.AppendLine("            title: { text: 'Jours' },");
            sb.AppendLine("            gauge: {");
            sb.AppendLine("                axis: { range: [0, 400] },");
            sb.AppendLine("                bar: { color: '#8b5cf6' },");
            sb.AppendLine("                steps: [");
            sb.AppendLine("                    { range: [0, 100], color: '#f3e8ff' },");
            sb.AppendLine("                    { range: [100, 200], color: '#e9d5ff' },");
            sb.AppendLine("                    { range: [200, 300], color: '#d8b4fe' },");
            sb.AppendLine("                    { range: [300, 400], color: '#c084fc' }");
            sb.AppendLine("                ],");
            sb.AppendLine("                threshold: { line: { color: 'green', width: 4 }, thickness: 0.75, value: 250 }");
            sb.AppendLine("            }");
            sb.AppendLine("        };");
            sb.AppendLine("        Plotly.newPlot('gauge2', [gauge2], { margin: { t: 30, b: 10 } }, {responsive: true});");

            sb.AppendLine("    </script>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");

            File.WriteAllText(outputPath, sb.ToString());
            Console.WriteLine($"Dashboard Churn Analysis généré : {outputPath}");
            Console.WriteLine("Ouvrez le fichier HTML dans un navigateur pour voir le dashboard interactif.");
        }
    }
}
