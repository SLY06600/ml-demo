error id: file:///C:/Users/Baraduc%20Sylvain/Desktop/MachinLearning/MachineLearning.java
file:///C:/Users/Baraduc%20Sylvain/Desktop/MachinLearning/MachineLearning.java
### com.thoughtworks.qdox.parser.ParseException: syntax error @[90,2]

error in qdox parser
file content:
```java
offset: 2600
uri: file:///C:/Users/Baraduc%20Sylvain/Desktop/MachinLearning/MachineLearning.java
text:
```scala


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

    //  Les dictionnaires en Java
    public static void main(String[] args) {
        java.util.HashMap<String, Integer> dictionary = new java.util.HashMap<>();
        dictionary.put("one", 1);
        dictionary.put("two", 2);
        dictionary.put("three", 3);
        System.out.println(dictionary.get("one")); // Output: 1
        System.out.println(dictionary.get("two")); // Output: 2
        System.out.println(dictionary.get("three")); // Output: 3   
        


}@@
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

QDox parse error in file:///C:/Users/Baraduc%20Sylvain/Desktop/MachinLearning/MachineLearning.java