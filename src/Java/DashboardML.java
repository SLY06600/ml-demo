

import java.io.FileWriter;
import java.io.IOException;
import java.io.PrintWriter;
import java.io.File;

/**
 * Classe pour créer des dashboards interactifs de Machine Learning
 */
public class DashboardML {
    private static String outputPath(String fileName) {
        File outputDir = new File("outputs");
        if (!outputDir.exists()) {
            outputDir.mkdirs();
        }
        return new File(outputDir, fileName).getPath();
    }
    
    /**
     * Crée un dashboard interactif d'analyse de churn
     * 
     * @param outputPath Chemin du fichier de sortie (HTML)
     */
    public static void creerDashboardChurnAnalysis(String outputPath) {
        try (PrintWriter writer = new PrintWriter(new FileWriter(outputPath))) {
            writer.println("<!DOCTYPE html>");
            writer.println("<html lang='fr'>");
            writer.println("<head>");
            writer.println("    <meta charset='UTF-8'>");
            writer.println("    <meta name='viewport' content='width=device-width, initial-scale=1.0'>");
            writer.println("    <title>Dashboard Machine Learning - Analyse Churn</title>");
            writer.println("    <script src='https://cdn.plot.ly/plotly-latest.min.js'></script>");
            writer.println("    <style>");
            writer.println("        * { margin: 0; padding: 0; box-sizing: border-box; }");
            writer.println("        body { font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif; background: #f5f7fa; }");
            writer.println("        .header { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px 30px; box-shadow: 0 2px 10px rgba(0,0,0,0.1); }");
            writer.println("        .header h1 { font-size: 28px; font-weight: 600; }");
            writer.println("        .header p { font-size: 14px; opacity: 0.9; margin-top: 5px; }");
            writer.println("        .container { max-width: 1400px; margin: 0 auto; padding: 20px; }");
            writer.println("        .grid { display: grid; grid-template-columns: repeat(12, 1fr); gap: 20px; margin-top: 20px; }");
            writer.println("        .card { background: white; border-radius: 12px; box-shadow: 0 2px 8px rgba(0,0,0,0.08); padding: 20px; }");
            writer.println("        .card-title { font-size: 16px; font-weight: 600; color: #2d3748; margin-bottom: 15px; }");
            writer.println("        .col-12 { grid-column: span 12; }");
            writer.println("        .col-8 { grid-column: span 8; }");
            writer.println("        .col-6 { grid-column: span 6; }");
            writer.println("        .col-4 { grid-column: span 4; }");
            writer.println("        .col-3 { grid-column: span 3; }");
            writer.println("        .graph { width: 100%; height: 100%; min-height: 300px; }");
            writer.println("        .graph-small { width: 100%; height: 250px; }");
            writer.println("        .stats-grid { display: grid; grid-template-columns: repeat(4, 1fr); gap: 15px; margin-bottom: 20px; }");
            writer.println("        .stat-card { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; padding: 20px; border-radius: 10px; text-align: center; }");
            writer.println("        .stat-card.green { background: linear-gradient(135deg, #11998e 0%, #38ef7d 100%); }");
            writer.println("        .stat-card.orange { background: linear-gradient(135deg, #f093fb 0%, #f5576c 100%); }");
            writer.println("        .stat-card.blue { background: linear-gradient(135deg, #4facfe 0%, #00f2fe 100%); }");
            writer.println("        .stat-value { font-size: 32px; font-weight: 700; margin-bottom: 5px; }");
            writer.println("        .stat-label { font-size: 13px; opacity: 0.9; }");
            writer.println("        table { width: 100%; border-collapse: collapse; }");
            writer.println("        th { background: #f7fafc; padding: 12px; text-align: left; font-weight: 600; color: #4a5568; font-size: 13px; }");
            writer.println("        td { padding: 12px; border-bottom: 1px solid #e2e8f0; color: #2d3748; font-size: 14px; }");
            writer.println("        tr:hover { background: #f7fafc; }");
            writer.println("        .update-section { background: white; border-radius: 12px; padding: 20px; margin-bottom: 20px; }");
            writer.println("        .update-form { display: flex; gap: 10px; align-items: center; }");
            writer.println("        .update-form input, .update-form select { padding: 10px; border: 1px solid #e2e8f0; border-radius: 6px; font-size: 14px; }");
            writer.println("        .update-form button { background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); color: white; border: none; padding: 10px 20px; border-radius: 6px; cursor: pointer; font-weight: 600; }");
            writer.println("        .update-form button:hover { opacity: 0.9; }");
            writer.println("        @media (max-width: 1024px) { .col-8, .col-6, .col-4, .col-3 { grid-column: span 12; } }");
            writer.println("    </style>");
            writer.println("</head>");
            writer.println("<body>");
            
            // Header
            writer.println("    <div class='header'>");
            writer.println("        <h1>📊 Dashboard Machine Learning - Analyse Churn Client</h1>");
            writer.println("        <p>Visualisation interactive des métriques de prédiction du taux d'attrition client</p>");
            writer.println("    </div>");
            
            writer.println("    <div class='container'>");
            
            // Update section
            writer.println("        <div class='update-section'>");
            writer.println("            <div class='card-title'>⚙️ Focus sur</div>");
            writer.println("            <div class='update-form'>");
            writer.println("                <select id='planSelector'>");
            writer.println("                    <option value='all'>Tous les plans</option>");
            writer.println("                    <option value='standard'>Standard</option>");
            writer.println("                    <option value='premium'>Premium</option>");
            writer.println("                    <option value='enterprise'>Enterprise</option>");
            writer.println("                </select>");
            writer.println("                <button onclick='updateDashboard()'>Mettre à jour</button>");
            writer.println("            </div>");
            writer.println("        </div>");
            
            // Stats cards
            writer.println("        <div class='stats-grid'>");
            writer.println("            <div class='stat-card'>");
            writer.println("                <div class='stat-value'>13.8%</div>");
            writer.println("                <div class='stat-label'>Taux Churn</div>");
            writer.println("            </div>");
            writer.println("            <div class='stat-card green'>");
            writer.println("                <div class='stat-value'>86.2%</div>");
            writer.println("                <div class='stat-label'>Taux Rétention</div>");
            writer.println("            </div>");
            writer.println("            <div class='stat-card orange'>");
            writer.println("                <div class='stat-value'>92.4%</div>");
            writer.println("                <div class='stat-label'>Accuracy Modèle</div>");
            writer.println("            </div>");
            writer.println("            <div class='stat-card blue'>");
            writer.println("                <div class='stat-value'>187</div>");
            writer.println("                <div class='stat-label'>Durée Moy. (jours)</div>");
            writer.println("            </div>");
            writer.println("        </div>");
            
            writer.println("        <div class='grid'>");
            
            // Graphiques
            writer.println("            <div class='card col-8'>");
            writer.println("                <div class='card-title'>📈 Évolution du Taux de Churn sur l'Année</div>");
            writer.println("                <div id='graph1' class='graph'></div>");
            writer.println("            </div>");
            
            writer.println("            <div class='card col-4'>");
            writer.println("                <div class='card-title'>🎯 Taux de Churn Actuel</div>");
            writer.println("                <div id='gauge1' class='graph-small'></div>");
            writer.println("            </div>");
            
            writer.println("            <div class='card col-6'>");
            writer.println("                <div class='card-title'>📊 Distribution Durée de Compte (Jours)</div>");
            writer.println("                <div id='graph3' class='graph'></div>");
            writer.println("            </div>");
            
            writer.println("            <div class='card col-6'>");
            writer.println("                <div class='card-title'>📋 Churn par Type de Plan d'Abonnement</div>");
            writer.println("                <div id='graph4' class='graph'></div>");
            writer.println("            </div>");
            
            writer.println("            <div class='card col-4'>");
            writer.println("                <div class='card-title'>💰 Charges Moyennes par Période</div>");
            writer.println("                <div id='graph5' class='graph'></div>");
            writer.println("            </div>");
            
            writer.println("            <div class='card col-4'>");
            writer.println("                <div class='card-title'>⏱️ Durée Moyenne de Compte</div>");
            writer.println("                <div id='gauge2' class='graph-small'></div>");
            writer.println("            </div>");
            
            writer.println("            <div class='card col-4'>");
            writer.println("                <div class='card-title'>📑 Synthèse Détaillée par Plan</div>");
            writer.println("                <table>");
            writer.println("                    <thead><tr><th>Plan</th><th>Churn</th><th>Rétention</th><th>Total</th></tr></thead>");
            writer.println("                    <tbody>");
            writer.println("                        <tr><td>📄 Standard</td><td>1,588</td><td>932</td><td>2,520</td></tr>");
            writer.println("                        <tr><td>⭐ Premium</td><td>708</td><td>890</td><td>1,598</td></tr>");
            writer.println("                        <tr><td>💎 Enterprise</td><td>467</td><td>978</td><td>1,445</td></tr>");
            writer.println("                    </tbody>");
            writer.println("                </table>");
            writer.println("            </div>");
            
            writer.println("        </div>");
            writer.println("    </div>");
            
            // JavaScript
            writer.println("    <script>");
            
            writer.println("        function updateDashboard() {");
            writer.println("            alert('Mise à jour du dashboard pour : ' + document.getElementById('planSelector').value);");
            writer.println("        }");
            writer.println("");
            
            // Graph 1: Evolution du taux de churn
            writer.println("        var trace1 = {");
            writer.println("            x: ['Jan', 'Fév', 'Mar', 'Avr', 'Mai', 'Jun', 'Jul', 'Aoû', 'Sep', 'Oct', 'Nov', 'Déc'],");
            writer.println("            y: [15.2, 14.8, 15.5, 14.2, 13.9, 13.2, 12.8, 13.1, 13.5, 13.8, 14.1, 13.8],");
            writer.println("            type: 'scatter',");
            writer.println("            mode: 'lines+markers',");
            writer.println("            name: 'Taux Churn',");
            writer.println("            line: { color: '#8b5cf6', width: 3 },");
            writer.println("            marker: { size: 8, color: '#8b5cf6' }");
            writer.println("        };");
            writer.println("        var layout1 = {");
            writer.println("            margin: { l: 50, r: 30, t: 20, b: 40 },");
            writer.println("            xaxis: { title: 'Mois', gridcolor: '#e2e8f0' },");
            writer.println("            yaxis: { title: 'Taux (%)', range: [10, 18], gridcolor: '#e2e8f0' },");
            writer.println("            hovermode: 'closest',");
            writer.println("            plot_bgcolor: '#fafafa',");
            writer.println("            paper_bgcolor: 'white'");
            writer.println("        };");
            writer.println("        Plotly.newPlot('graph1', [trace1], layout1, {responsive: true});");
            writer.println("");
            
            // Gauge 1
            writer.println("        var gauge1 = {");
            writer.println("            type: 'indicator',");
            writer.println("            mode: 'gauge+number',");
            writer.println("            value: 13.8,");
            writer.println("            title: { text: 'Churn %', font: { size: 18 } },");
            writer.println("            number: { suffix: '%', font: { size: 40 } },");
            writer.println("            gauge: {");
            writer.println("                axis: { range: [0, 30], tickwidth: 1, tickcolor: '#4a5568' },");
            writer.println("                bar: { color: '#f5576c', thickness: 0.75 },");
            writer.println("                bgcolor: 'white',");
            writer.println("                borderwidth: 2,");
            writer.println("                bordercolor: '#e2e8f0',");
            writer.println("                steps: [");
            writer.println("                    { range: [0, 10], color: '#d1fae5' },");
            writer.println("                    { range: [10, 20], color: '#fed7aa' },");
            writer.println("                    { range: [20, 30], color: '#fecaca' }");
            writer.println("                ],");
            writer.println("                threshold: {");
            writer.println("                    line: { color: 'red', width: 4 },");
            writer.println("                    thickness: 0.75,");
            writer.println("                    value: 15");
            writer.println("                }");
            writer.println("            }");
            writer.println("        };");
            writer.println("        Plotly.newPlot('gauge1', [gauge1], { margin: { t: 40, b: 10, l: 30, r: 30 } }, {responsive: true});");
            writer.println("");
            
            // Graph 3: Histogramme
            writer.println("        var x_values = [];");
            writer.println("        for (var i = 0; i < 200; i++) {");
            writer.println("            x_values.push(Math.random() * 300 + 50);");
            writer.println("        }");
            writer.println("        var trace3 = {");
            writer.println("            x: x_values,");
            writer.println("            type: 'histogram',");
            writer.println("            nbinsx: 30,");
            writer.println("            marker: { color: '#8b5cf6', line: { color: '#6d28d9', width: 1 } },");
            writer.println("            name: 'Durée'");
            writer.println("        };");
            writer.println("        var layout3 = {");
            writer.println("            margin: { l: 50, r: 30, t: 20, b: 40 },");
            writer.println("            xaxis: { title: 'Durée (jours)', gridcolor: '#e2e8f0' },");
            writer.println("            yaxis: { title: 'Nombre de comptes', gridcolor: '#e2e8f0' },");
            writer.println("            bargap: 0.05,");
            writer.println("            plot_bgcolor: '#fafafa'");
            writer.println("        };");
            writer.println("        Plotly.newPlot('graph3', [trace3], layout3, {responsive: true});");
            writer.println("");
            
            // Graph 4: Barres empilées
            writer.println("        var trace4a = {");
            writer.println("            x: ['Standard', 'Premium', 'Enterprise'],");
            writer.println("            y: [1588, 708, 467],");
            writer.println("            name: 'Churn',");
            writer.println("            type: 'bar',");
            writer.println("            marker: { color: '#8b5cf6' }");
            writer.println("        };");
            writer.println("        var trace4b = {");
            writer.println("            x: ['Standard', 'Premium', 'Enterprise'],");
            writer.println("            y: [932, 890, 978],");
            writer.println("            name: 'Rétention',");
            writer.println("            type: 'bar',");
            writer.println("            marker: { color: '#10b981' }");
            writer.println("        };");
            writer.println("        var layout4 = {");
            writer.println("            margin: { l: 50, r: 30, t: 20, b: 60 },");
            writer.println("            barmode: 'stack',");
            writer.println("            xaxis: { title: 'Type de Plan' },");
            writer.println("            yaxis: { title: 'Nombre de Clients', gridcolor: '#e2e8f0' },");
            writer.println("            plot_bgcolor: '#fafafa'");
            writer.println("        };");
            writer.println("        Plotly.newPlot('graph4', [trace4a, trace4b], layout4, {responsive: true});");
            writer.println("");
            
            // Graph 5: Bubble chart
            writer.println("        var trace5 = {");
            writer.println("            x: ['Jour', 'Soir', 'Nuit', 'International'],");
            writer.println("            y: [30.15, 17.52, 13.85, 8.47],");
            writer.println("            mode: 'markers',");
            writer.println("            marker: {");
            writer.println("                size: [100, 90, 80, 65],");
            writer.println("                color: ['#fbbf24', '#10b981', '#f59e0b', '#ef4444'],");
            writer.println("                opacity: 0.85,");
            writer.println("                line: { width: 2, color: 'white' }");
            writer.println("            },");
            writer.println("            text: ['30.15€', '17.52€', '13.85€', '8.47€'],");
            writer.println("            textposition: 'middle center',");
            writer.println("            textfont: { size: 16, color: 'white', family: 'Arial Black' },");
            writer.println("            type: 'scatter'");
            writer.println("        };");
            writer.println("        var layout5 = {");
            writer.println("            margin: { l: 50, r: 30, t: 20, b: 60 },");
            writer.println("            xaxis: { title: 'Période de Facturation' },");
            writer.println("            yaxis: { title: 'Charge Moyenne (€)', gridcolor: '#e2e8f0' },");
            writer.println("            showlegend: false,");
            writer.println("            plot_bgcolor: '#fafafa'");
            writer.println("        };");
            writer.println("        Plotly.newPlot('graph5', [trace5], layout5, {responsive: true});");
            writer.println("");
            
            // Gauge 2
            writer.println("        var gauge2 = {");
            writer.println("            type: 'indicator',");
            writer.println("            mode: 'gauge+number',");
            writer.println("            value: 187,");
            writer.println("            title: { text: 'Jours', font: { size: 18 } },");
            writer.println("            number: { font: { size: 40 } },");
            writer.println("            gauge: {");
            writer.println("                axis: { range: [0, 400], tickwidth: 1, tickcolor: '#4a5568' },");
            writer.println("                bar: { color: '#10b981', thickness: 0.75 },");
            writer.println("                bgcolor: 'white',");
            writer.println("                borderwidth: 2,");
            writer.println("                bordercolor: '#e2e8f0',");
            writer.println("                steps: [");
            writer.println("                    { range: [0, 100], color: '#f3e8ff' },");
            writer.println("                    { range: [100, 200], color: '#e9d5ff' },");
            writer.println("                    { range: [200, 300], color: '#d8b4fe' },");
            writer.println("                    { range: [300, 400], color: '#c084fc' }");
            writer.println("                ],");
            writer.println("                threshold: {");
            writer.println("                    line: { color: '#10b981', width: 4 },");
            writer.println("                    thickness: 0.75,");
            writer.println("                    value: 250");
            writer.println("                }");
            writer.println("            }");
            writer.println("        };");
            writer.println("        Plotly.newPlot('gauge2', [gauge2], { margin: { t: 40, b: 10, l: 30, r: 30 } }, {responsive: true});");
            
            writer.println("    </script>");
            writer.println("</body>");
            writer.println("</html>");
            
            System.out.println("Dashboard Churn Analysis généré avec succès : " + outputPath);
            System.out.println("Ouvrez le fichier HTML dans un navigateur pour voir le dashboard interactif!");
            
        } catch (IOException e) {
            System.err.println("Erreur lors de la création du fichier HTML : " + e.getMessage());
            e.printStackTrace();
        }
    }
    
    /**
     * Méthode principale pour tester le dashboard
     */
    public static void main(String[] args) {
        System.out.println("=== Génération du Dashboard Machine Learning ===\n");
        
        creerDashboardChurnAnalysis(outputPath("dashboard_churn_ml_java.html"));
        
        System.out.println("\n=== Génération terminée ===");
    }
}
