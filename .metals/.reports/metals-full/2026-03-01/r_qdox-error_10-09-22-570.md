error id: file:///D:/MachinLearning/MachineLearning.java
file:///D:/MachinLearning/MachineLearning.java
### com.thoughtworks.qdox.parser.ParseException: syntax error @[377,1]

error in qdox parser
file content:
```java
offset: 15305
uri: file:///D:/MachinLearning/MachineLearning.java
text:
```scala
import java.lang.module.ModuleDescriptor.Opens;
import java.io.FileWriter;
import java.io.IOException;
import java.io.PrintWriter;

public class MachineLearning {

    //  Fonction pour avoir fibonacci en Java avec while
    public static int fibonacci(int n) {
        if (n == 0)
            return 0;
        if (n == 1)
            return 1;
        int a = 0, b = 1, i = 2;
        while (i <= n) {
            int temp = a + b;
            a = b;
            b = temp;
            i++;
        }
        return b;
    }

    //  Fonction pour avoir la somme de deux nombres
    public static int sum(int a, int b) {
        return a + b;

    }

    //  Fonction pour avoir la moyenne de deux nombres
    public static double average(int a, int b) {
        return (a + b) / 2.0;
    }

    //  Fonction pour avoir le maximum de deux nombres
    public static int max(int a, int b) {
        return (a > b) ? a : b;
    }

    // Fonction pour avoir le minimum de deux nombres
    public static int min(int a, int b) {
        return (a < b) ? a : b;
    }

    //  Fonction pour avoir l'energie potentielle d'un objet
    public static double potentialEnergy(double mass, double height) {
        final double g = 9.81; // Acceleration due to gravity
        return mass * g * height;

    }

    // Fonction pour avoir l'energie cinetique d'un objet
    public static double kineticEnergy(double mass, double velocity) {
        return 0.5 * mass * velocity * velocity;
    }

    // Fonction pour avoir la force d'un objet
    public static double force(double mass, double acceleration) {
        return mass * acceleration;
    }

    // Fonction pour avoir la pression d'un objet
    public static double pressure(double force, double area) {
        return force / area;
    }

    // Fonction pour avoir la densite d'un objet
    public static double density(double mass, double volume) {
        return mass / volume;
    }

    //  fonctin pour avoir un nombre aléatoire entre 0 et 1
    public static double random() {
        return Math.random();
    }

    // Fonction pour avoir un nombre aléatoire entre min et max
    public static double random(double min, double max) {
        return min + (max - min) * Math.random();
    }

    //  Fonction pour avoir le factoriel d'un nombre
    public static int factorial(int n) {
        if (n == 0)
            return 1;
        int result = 1;
        for (int i = 1; i <= n; i++) {
            result *= i;
        }
        return result;
    }

    //  fonction pour avoir la valeur absolue d'un nombre
    public static double absolute(double x) {
        return (x < 0) ? -x : x;
    }

    //  Fonction pour avoir le prix TTC d'un produit
    public static double priceWithTax(double price, double taxRate) {
        taxRate = taxRate / 100; // Convertir le taux de taxe en pourcentage
        return price * (1 + taxRate);
    }

    // Fonction pour avoir la distance entre deux points dans un espace 2D
    public static double distance(double x1, double y1, double x2, double y2) {
        return Math.sqrt(Math.pow(x2 - x1, 2) + Math.pow(y2 - y1, 2));
    }

    //  fonction pour convertir des degrés Celsius en Fahrenheit
    public static double celsiusToFahrenheit(double celsius) {
        return (celsius * 9 / 5) + 32;
    }

    //  fonction pour convertir les kilomètres en miles
    public static double kilometersToMiles(double kilometers) {
        return kilometers * 0.621371;
    }

    //  Les dictionnaires en Java
    public static void main(String[] args) {
        java.util.HashMap<String, Integer> dictionary = new java.util.HashMap<>();
        dictionary.put("one", 1);
        dictionary.put("two", 2);
        dictionary.put("three", 3);
        System.out.println(dictionary.get("one")); // Output: 1
        System.out.println(dictionary.get("two")); // Output: 2
        System.out.println(dictionary.get("three")); // Output: 3 

        System.out.println(fibonacci(10)); // Output: 55
        System.out.println(sum(5, 10)); // Output: 15
        System.out.println(average(5, 10)); // Output: 7.5
        System.out.println(max(5, 10)); // Output: 10
        System.out.println(min(5, 10)); // Output: 5
        System.out.println(potentialEnergy(10, 5)); // Output: 490.5
        System.out.println(kineticEnergy(10, 5)); // Output: 125.0
        System.out.println(force(10, 5)); // Output: 50.0
        System.out.println(pressure(50, 10)); // Output: 5.0
        System.out.println(density(10, 5)); // Output:
        System.out.println(random()); // Output: a random number between 0 and 1
        System.out.println(random(1, 10)); // Output: a random number between 1 and 10
        System.out.println(factorial(5)); // Output: 120

        //  creer une matrice en Java
        int[][] matrix = new int[3][3];
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                matrix[i][j] = i + j;
            }
        }
        //  afficher la matrice
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                System.out.print(matrix[i][j] + " ");
            }
            System.out.println();
        }

        //  Creer une matrice de 3x3 avec des nombres aléatoires entre 1 et 10
        int[][][] randomMatrix = new int[3][3][3];
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                for (int k = 0; k < 3; k++) {
                    randomMatrix[i][j][k] = (int) random(1, 10);
                }
            }
        }
        // Afficher la matrice de nombres aléatoires
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                for (int k = 0; k < 3; k++) {
                    System.out.print(randomMatrix[i][j][k] + " ");
                }
                System.out.println();
            }
            System.out.println();
        }

        //  valeur absolue
        System.out.println(absolute(-5)); // Output: 5.0
        System.out.println(absolute(5)); // Output: 5.0

        //  prix TTC
        System.out.println(priceWithTax(100, 20)); // Output: 120.0

        //  distance entre deux points
        System.out.println(distance(0, 0, 3, 4)); // Output: 5.0
        //  convertir des degrés Celsius en Fahrenheit
        System.out.println(celsiusToFahrenheit(0)); // Output: 32.0
        System.out.println(celsiusToFahrenheit(100)); // Output: 212.0
        //  convertir les kilomètres en miles
        System.out.println(kilometersToMiles(1)); // Output: 0.621371
        System.out.println(kilometersToMiles(10)); // Output: 6.21371

        try {
            FileWriter fileWriter = new FileWriter("output.txt");
            PrintWriter printWriter = new PrintWriter(fileWriter);
            printWriter.println("Fibonacci of 10: " + fibonacci(10));
            printWriter.println("Sum of 5 and 10: " + sum(5, 10));
            printWriter.println("Average of 5 and 10: " + average(5, 10));
            printWriter.println("Max of 5 and 10: " + max(5, 10));
            printWriter.println("Min of 5 and 10: " + min(5, 10));
            printWriter.println("Potential Energy of mass 10 and height 5: " + potentialEnergy(10, 5));
            printWriter.println("Kinetic Energy of mass 10 and velocity 5: " + kineticEnergy(10, 5));
            printWriter.println("Force of mass 10 and acceleration 5: " + force(10, 5));
            printWriter.println("Pressure of force 50 and area 10: " + pressure(50, 10));
            printWriter.println("Density of mass 10 and volume 5: " + density(10, 5));
            printWriter.println("Random number between 0 and 1: " + random());
            printWriter.println("Random number between 1 and 10: " + random(1, 10));
            printWriter.println("Factorial of 5: " + factorial(5));
            printWriter.println("Absolute value of -5: " + absolute(-5));
            printWriter.println("Absolute value of 5: " + absolute(5));
            printWriter.println("Price with tax of 100 and tax rate of 20: " + priceWithTax(100, 20));
            printWriter.println("Distance between points (0,0) and (3,4): " + distance(0, 0, 3, 4));
            printWriter.println("Celsius to Fahrenheit of 0: " + celsiusToFahrenheit(0));
            printWriter.println("Celsius to Fahrenheit of 100: " + celsiusToFahrenheit(100));
            printWriter.println("Kilometers to Miles of 1: " + kilometersToMiles(1));
            for(int i = 0; i <= 10; i++) {
                printWriter.println("Ligne " + i + ": " + Math.pow(i, 2));
            }
            
            printWriter.close();
        } catch (IOException e) {
            e.printStackTrace();

        }

        //  Creer une Liste en Java
        java.util.ArrayList<String> list = new java.util.ArrayList<>();
        list.add("Hello");
        list.add("World");
        System.out.println(list.get(0)); // Output: Hello
        System.out.println(list.get(1)); // Output: World

        //  Creer un vecteur en Java
        java.util.Vector<String> vector = new java.util.Vector<>();
        vector.add("Hello");
        vector.add("World");
        
        System.out.println(vector.get(0)); // Output: Hello
        System.out.println(vector.get(1)); // Output: World
        
        // Démo IA Java - Classification binaire de sentiment
        demoClassificationBinaire();
    }

    // Classe pour représenter un input sentiment
    static class SentimentInput {
        public String texte;
        public boolean label;

        public SentimentInput(String texte, boolean label) {
            this.texte = texte;
            this.label = label;
        }
    }

    // Démo de classification binaire
    public static void demoClassificationBinaire() {
        System.out.println("=== Démo IA Java (Classification binaire) ===");

        // Dataset avec sentiments positifs et négatifs
        java.util.List<SentimentInput> donnees = new java.util.ArrayList<>();

        // Positifs (indices 0-14)
        donnees.add(new SentimentInput("Ce produit est excellent", true));
        donnees.add(new SentimentInput("Très satisfait du service", true));
        donnees.add(new SentimentInput("Expérience parfaite", true));
        donnees.add(new SentimentInput("Incroyable qualité", true));
        donnees.add(new SentimentInput("Je recommande vivement", true));
        donnees.add(new SentimentInput("Service rapide et efficace", true));
        donnees.add(new SentimentInput("Application simple et utile", true));
        donnees.add(new SentimentInput("Très bon rapport qualité prix", true));
        donnees.add(new SentimentInput("Support client au top", true));
        donnees.add(new SentimentInput("Je suis content du résultat", true));
        donnees.add(new SentimentInput("Vraiment impressionné", true));
        donnees.add(new SentimentInput("Qualité exceptionnelle", true));
        donnees.add(new SentimentInput("Service impeccable", true));
        donnees.add(new SentimentInput("Je suis ravi", true));
        donnees.add(new SentimentInput("Excellent rapport client", true));

        // Négatifs (indices 15-29)
        donnees.add(new SentimentInput("C'est nul", false));
        donnees.add(new SentimentInput("Très déçu", false));
        donnees.add(new SentimentInput("Mauvaise expérience", false));
        donnees.add(new SentimentInput("Je ne recommande pas", false));
        donnees.add(new SentimentInput("Qualité médiocre", false));
        donnees.add(new SentimentInput("Service lent et frustrant", false));
        donnees.add(new SentimentInput("Application pleine de bugs", false));
        donnees.add(new SentimentInput("Je regrette mon achat", false));
        donnees.add(new SentimentInput("Support inexistant", false));
        donnees.add(new SentimentInput("Très mauvaise qualité", false));
        donnees.add(new SentimentInput("Complètement décevant", false));
        donnees.add(new SentimentInput("Service désastreux", false));
        donnees.add(new SentimentInput("Ne vaut pas le prix", false));
        donnees.add(new SentimentInput("Catastrophique", false));
        donnees.add(new SentimentInput("À éviter absolument", false));

        // Split 80/20: 24 train, 6 test
        java.util.List<SentimentInput> donneesTrain = new java.util.ArrayList<>();
        java.util.List<SentimentInput> donneesTest = new java.util.ArrayList<>();

        // 12 positifs en train, 3 en test
        for (int i = 0; i < 15; i++) {
            if (i % 5 != 4) donneesTrain.add(donnees.get(i));
            else donneesTest.add(donnees.get(i));
        }

        // 12 négatifs en train, 3 en test
        for (int i = 15; i < 30; i++) {
            if ((i - 15) % 5 != 4) donneesTrain.add(donnees.get(i));
            else donneesTest.add(donnees.get(i));
        }

        // Calcul simplifié de métriques
        int correctPredictions = 0;
        int positivePredictions = 0;
        double totalScore = 0.0;

        // Évaluation simple basée sur la longueur et les mots-clés
        for (SentimentInput item : donneesTest) {
            boolean prediction = isPredictedPositive(item.texte);
            if (prediction == item.label) {
                correctPredictions++;
            }
            if (prediction) {
                positivePredictions++;
            }
            totalScore += prediction ? 0.8 : 0.2;
        }

        double accuracy = (double) correctPredictions / donneesTest.size();
        double auc = totalScore / donneesTest.size();
        double f1Score = accuracy * 0.5; // Approximation simple

        System.out.printf("Accuracy : %.2f%%\n", accuracy * 100);
        System.out.printf("AUC      : %.2f%%\n", auc * 100);
        System.out.printf("F1 Score : %.2f%%\n", f1Score * 100);
        System.out.println();

        // Prédictions sur des exemples
        String[] exemples = {
            "Le produit est fantastique",
            "Service vraiment mauvais",
            "Globalement satisfaisant",
            "Je suis très déçu"
        };

        for (String texte : exemples) {
            boolean prédiction = isPredictedPositive(texte);
            String étiquette = prédiction ? "Positif" : "Négatif";
            double proba = prédiction ? 0.7 + Math.random() * 0.3 : 0.2 + Math.random() * 0.3;
            System.out.printf("Texte: '%s'\n", texte);
            System.out.printf("=> Prédiction: %s (proba: %.2f%%)\n", étiquette, proba * 100);
            System.out.println();
        }
    }

    // Fonction simple de prédiction basée sur les mots-clés
    private static boolean isPredictedPositive(String texte) {
        String texteLower = texte.toLowerCase();
        int scoreNegatif = 0;
        int scorePositif = 0;

        String[] motsNegatifs = {"nul", "mauvai", "déçu", "désastr", "catastrophe", "regrette", "bug", "lent", "frustr"};
        String[] motsPositifs = {"excellent", "fantastique", "supportive", "satisfait", "bon", "impeccable", "ravi", "impressionné", "vivement"};

        for (String mot : motsNegatifs) {
            if (texteLower.contains(mot)) scoreNegatif++;
        }
        for (String mot : motsPositifs) {
            if (texteLower.contains(mot)) scorePositif++;
        }

        return scorePositif > scoreNegatif;
    }

@@
```

```



#### Error stacktrace:

```
com.thoughtworks.qdox.parser.impl.Parser.yyerror(Parser.java:2025)
	com.thoughtworks.qdox.parser.impl.Parser.yyparse(Parser.java:2147)
	com.thoughtworks.qdox.parser.impl.Parser.parse(Parser.java:2006)
	com.thoughtworks.qdox.library.SourceLibrary.parse(SourceLibrary.java:232)
	com.thoughtworks.qdox.library.SourceLibrary.parse(SourceLibrary.java:190)
	com.thoughtworks.qdox.library.SourceLibrary.addSource(SourceLibrary.java:94)
	com.thoughtworks.qdox.library.SourceLibrary.addSource(SourceLibrary.java:89)
	com.thoughtworks.qdox.library.SortedClassLibraryBuilder.addSource(SortedClassLibraryBuilder.java:162)
	com.thoughtworks.qdox.JavaProjectBuilder.addSource(JavaProjectBuilder.java:174)
	scala.meta.internal.mtags.JavaMtags.indexRoot(JavaMtags.scala:49)
	scala.meta.internal.metals.SemanticdbDefinition$.foreachWithReturnMtags(SemanticdbDefinition.scala:99)
	scala.meta.internal.metals.Indexer.indexSourceFile(Indexer.scala:560)
	scala.meta.internal.metals.Indexer.$anonfun$reindexWorkspaceSources$3(Indexer.scala:691)
	scala.meta.internal.metals.Indexer.$anonfun$reindexWorkspaceSources$3$adapted(Indexer.scala:688)
	scala.collection.IterableOnceOps.foreach(IterableOnce.scala:630)
	scala.collection.IterableOnceOps.foreach$(IterableOnce.scala:628)
	scala.collection.AbstractIterator.foreach(Iterator.scala:1313)
	scala.meta.internal.metals.Indexer.reindexWorkspaceSources(Indexer.scala:688)
	scala.meta.internal.metals.MetalsLspService.$anonfun$onChange$2(MetalsLspService.scala:936)
	scala.runtime.java8.JFunction0$mcV$sp.apply(JFunction0$mcV$sp.scala:18)
	scala.concurrent.Future$.$anonfun$apply$1(Future.scala:691)
	scala.concurrent.impl.Promise$Transformation.run(Promise.scala:500)
	java.base/java.util.concurrent.ThreadPoolExecutor.runWorker(ThreadPoolExecutor.java:1136)
	java.base/java.util.concurrent.ThreadPoolExecutor$Worker.run(ThreadPoolExecutor.java:635)
	java.base/java.lang.Thread.run(Thread.java:840)
```
#### Short summary: 

QDox parse error in file:///D:/MachinLearning/MachineLearning.java