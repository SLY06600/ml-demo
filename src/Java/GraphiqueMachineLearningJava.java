import java.io.FileWriter;
import java.io.IOException;
import java.io.PrintWriter;
import java.io.File;

public class GraphiqueMachineLearningJava {
    private static String outputPath(String fileName) {
        File outputDir = new File("outputs");
        if (!outputDir.exists()) {
            outputDir.mkdirs();
        }
        return new File(outputDir, fileName).getPath();
    }
    
    /**
     * Crée un graphique 3D de la fonction coût J(x, y) avec une surface colorée
     * Génère un fichier HTML interactif utilisant Plotly.js
     * 
     * @param outputPath Chemin du fichier de sortie (HTML)
     */
    public static void creerGraphiqueFonctionCout3D(String outputPath) {
        try (PrintWriter writer = new PrintWriter(new FileWriter(outputPath))) {
            writer.println("<!DOCTYPE html>");
            writer.println("<html>");
            writer.println("<head>");
            writer.println("    <meta charset='UTF-8'>");
            writer.println("    <title>Fonction Coût 3D - Machine Learning</title>");
            writer.println("    <script src='https://cdn.plot.ly/plotly-latest.min.js'></script>");
            writer.println("    <style>");
            writer.println("        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; }");
            writer.println("        h1 { text-align: center; color: #333; }");
            writer.println("        #graph3d { width: 100%; height: 800px; }");
            writer.println("    </style>");
            writer.println("</head>");
            writer.println("<body>");
            writer.println("    <h1>Fonction Coût J(X, Y) - Visualisation 3D</h1>");
            writer.println("    <div id='graph3d'></div>");
            writer.println("    <script>");
            
            // Génération des données pour la surface 3D
            int resolution = 100;
            
            writer.println("        // Génération des données pour la surface 3D");
            writer.println("        var x = [];");
            writer.println("        var y = [];");
            writer.println("        var z = [];");
            writer.println("");
            writer.println("        // Créer la grille de points");
            writer.println("        for (var i = 0; i < " + resolution + "; i++) {");
            writer.println("            var zRow = [];");
            writer.println("            for (var j = 0; j < " + resolution + "; j++) {");
            writer.println("                var xVal = i / " + (resolution - 1.0) + ";");
            writer.println("                var yVal = j / " + (resolution - 1.0) + ";");
            writer.println("                ");
            writer.println("                if (i === 0) y.push(yVal);");
            writer.println("                ");
            writer.println("                // Fonction coût complexe avec minima et maxima locaux");
            writer.println("                var zVal = Math.sin(5 * xVal) * Math.cos(5 * yVal) * 2 +");
            writer.println("                          Math.pow(xVal - 0.3, 2) * 8 +");
            writer.println("                          Math.pow(yVal - 0.5, 2) * 8 +");
            writer.println("                          Math.sin(3 * xVal + 2 * yVal) * 1.5 -");
            writer.println("                          Math.exp(-((Math.pow(xVal - 0.7, 2) + Math.pow(yVal - 0.3, 2)) / 0.05)) * 4;");
            writer.println("                ");
            writer.println("                zRow.push(zVal);");
            writer.println("            }");
            writer.println("            x.push(i / " + (resolution - 1.0) + ");");
            writer.println("            z.push(zRow);");
            writer.println("        }");
            writer.println("");
            
            // Configuration du graphique Plotly
            writer.println("        // Configuration de la surface 3D");
            writer.println("        var data = [{");
            writer.println("            type: 'surface',");
            writer.println("            x: x,");
            writer.println("            y: y,");
            writer.println("            z: z,");
            writer.println("            colorscale: 'Jet',");
            writer.println("            contours: {");
            writer.println("                z: {");
            writer.println("                    show: true,");
            writer.println("                    usecolormap: true,");
            writer.println("                    highlightcolor: 'limegreen',");
            writer.println("                    project: { z: false }");
            writer.println("                }");
            writer.println("            },");
            writer.println("            colorbar: {");
            writer.println("                title: 'Coût J',");
            writer.println("                titleside: 'right'");
            writer.println("            }");
            writer.println("        }];");
            writer.println("");
            
            // Layout et configuration de la caméra
            writer.println("        // Configuration du layout");
            writer.println("        var layout = {");
            writer.println("            title: {");
            writer.println("                text: 'Fonction Coût J(X, Y) - Surface 3D avec Minima Locaux',");
            writer.println("                font: { size: 18 }");
            writer.println("            },");
            writer.println("            scene: {");
            writer.println("                xaxis: { ");
            writer.println("                    title: 'Paramètre X',");
            writer.println("                    gridcolor: 'rgb(200, 200, 200)',");
            writer.println("                    showbackground: true");
            writer.println("                },");
            writer.println("                yaxis: { ");
            writer.println("                    title: 'Paramètre Y',");
            writer.println("                    gridcolor: 'rgb(200, 200, 200)',");
            writer.println("                    showbackground: true");
            writer.println("                },");
            writer.println("                zaxis: { ");
            writer.println("                    title: 'Coût J(X, Y)',");
            writer.println("                    gridcolor: 'rgb(200, 200, 200)',");
            writer.println("                    showbackground: true");
            writer.println("                },");
            writer.println("                camera: {");
            writer.println("                    eye: { x: 1.5, y: 1.5, z: 1.3 }");
            writer.println("                }");
            writer.println("            },");
            writer.println("            autosize: true,");
            writer.println("            margin: { l: 0, r: 0, b: 0, t: 50 }");
            writer.println("        };");
            writer.println("");
            
            writer.println("        // Configuration pour l'interactivité");
            writer.println("        var config = {");
            writer.println("            responsive: true,");
            writer.println("            displayModeBar: true,");
            writer.println("            displaylogo: false");
            writer.println("        };");
            writer.println("");
            
            writer.println("        // Créer le graphique");
            writer.println("        Plotly.newPlot('graph3d', data, layout, config);");
            writer.println("    </script>");
            writer.println("</body>");
            writer.println("</html>");
            
            System.out.println("Graphique 3D généré avec succès : " + outputPath);
            System.out.println("Ouvrez le fichier HTML dans un navigateur web pour voir la visualisation interactive.");
            
        } catch (IOException e) {
            System.err.println("Erreur lors de la création du fichier HTML : " + e.getMessage());
            e.printStackTrace();
        }
    }
    
    /**
     * Crée un graphique 2D de contours de la fonction coût
     * 
     * @param outputPath Chemin du fichier de sortie (HTML)
     */
    public static void creerGraphiqueFonctionCout2D(String outputPath) {
        try (PrintWriter writer = new PrintWriter(new FileWriter(outputPath))) {
            writer.println("<!DOCTYPE html>");
            writer.println("<html>");
            writer.println("<head>");
            writer.println("    <meta charset='UTF-8'>");
            writer.println("    <title>Fonction Coût 2D - Machine Learning</title>");
            writer.println("    <script src='https://cdn.plot.ly/plotly-latest.min.js'></script>");
            writer.println("    <style>");
            writer.println("        body { font-family: Arial, sans-serif; margin: 0; padding: 20px; }");
            writer.println("        h1 { text-align: center; color: #333; }");
            writer.println("        .graph-container { display: flex; justify-content: space-around; }");
            writer.println("        .graph { width: 48%; height: 600px; }");
            writer.println("    </style>");
            writer.println("</head>");
            writer.println("<body>");
            writer.println("    <h1>Fonction Coût J(a, b) - Comparaison Normalisé vs Non-Normalisé</h1>");
            writer.println("    <div class='graph-container'>");
            writer.println("        <div id='graph1' class='graph'></div>");
            writer.println("        <div id='graph2' class='graph'></div>");
            writer.println("    </div>");
            writer.println("    <script>");
            
            int resolution = 300;
            
            // Graphique 1 : Non normalisé
            writer.println("        // Graphique 1 : Fonction coût non normalisée");
            writer.println("        var a1 = [], b1 = [], z1 = [];");
            writer.println("        for (var i = 0; i < " + resolution + "; i++) {");
            writer.println("            var z1Row = [];");
            writer.println("            for (var j = 0; j < " + resolution + "; j++) {");
            writer.println("                var aVal = 0.001 + i * (0.057 - 0.001) / " + (resolution - 1.0) + ";");
            writer.println("                var bVal = j / " + (resolution - 1.0) + ";");
            writer.println("                if (i === 0) b1.push(bVal);");
            writer.println("                var J = 8.0 + 0.5 * Math.pow(aVal - 0.029, 2) / 0.0003 + 0.8 * Math.pow(bVal - 0.5, 2) - 0.6 * (aVal - 0.029) * (bVal - 0.5) / 0.05;");
            writer.println("                z1Row.push(J);");
            writer.println("            }");
            writer.println("            a1.push(0.001 + i * (0.057 - 0.001) / " + (resolution - 1.0) + ");");
            writer.println("            z1.push(z1Row);");
            writer.println("        }");
            writer.println("");
            
            // Graphique 2 : Normalisé
            writer.println("        // Graphique 2 : Fonction coût normalisée");
            writer.println("        var a2 = [], b2 = [], z2 = [];");
            writer.println("        for (var i = 0; i < " + resolution + "; i++) {");
            writer.println("            var z2Row = [];");
            writer.println("            for (var j = 0; j < " + resolution + "; j++) {");
            writer.println("                var aVal = i / " + (resolution - 1.0) + ";");
            writer.println("                var bVal = j / " + (resolution - 1.0) + ";");
            writer.println("                if (i === 0) b2.push(bVal);");
            writer.println("                var J = (Math.pow(aVal - 0.5, 2) + Math.pow(bVal - 0.5, 2)) * 2.5 + 0.2;");
            writer.println("                z2Row.push(J);");
            writer.println("            }");
            writer.println("            a2.push(i / " + (resolution - 1.0) + ");");
            writer.println("            z2.push(z2Row);");
            writer.println("        }");
            writer.println("");
            
            writer.println("        var data1 = [{");
            writer.println("            type: 'contour',");
            writer.println("            x: a1, y: b1, z: z1,");
            writer.println("            colorscale: 'Viridis',");
            writer.println("            contours: { showlabels: true },");
            writer.println("            colorbar: { title: 'Coût J' }");
            writer.println("        }];");
            writer.println("");
            writer.println("        var data2 = [{");
            writer.println("            type: 'contour',");
            writer.println("            x: a2, y: b2, z: z2,");
            writer.println("            colorscale: 'Viridis',");
            writer.println("            contours: { showlabels: true },");
            writer.println("            colorbar: { title: 'Coût J' }");
            writer.println("        }];");
            writer.println("");
            
            writer.println("        var layout1 = { title: 'Fonction coût non normalisée J(a,b)', xaxis: { title: 'pente a' }, yaxis: { title: 'ordonnée b' } };");
            writer.println("        var layout2 = { title: 'Fonction coût normalisée J(a,b)', xaxis: { title: 'pente a' }, yaxis: { title: 'ordonnée b' } };");
            writer.println("");
            
            writer.println("        Plotly.newPlot('graph1', data1, layout1);");
            writer.println("        Plotly.newPlot('graph2', data2, layout2);");
            writer.println("    </script>");
            writer.println("</body>");
            writer.println("</html>");
            
            System.out.println("Graphique 2D généré avec succès : " + outputPath);
            
        } catch (IOException e) {
            System.err.println("Erreur lors de la création du fichier HTML : " + e.getMessage());
            e.printStackTrace();
        }
    }
    
    /**
     * Méthode principale pour tester les graphiques
     */
    public static void main(String[] args) {
        System.out.println("=== Génération des Graphiques Machine Learning ===\n");
        
        // Générer le graphique 3D
        creerGraphiqueFonctionCout3D(outputPath("graphique_fonction_cout_3d_java.html"));
        
        // Générer le graphique 2D
        creerGraphiqueFonctionCout2D(outputPath("graphique_fonction_cout_2d_java.html"));
        
        System.out.println("\n=== Génération terminée ===");
        System.out.println("Fichiers HTML créés. Ouvrez-les dans votre navigateur pour voir les visualisations.");
    }
}
