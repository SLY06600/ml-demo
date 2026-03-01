from sklearn.datasets import load_iris
# Regrouper tous les imports en tout début de fichier
import numpy as np
import matplotlib.pyplot as plt



## Utiliser x_plot et y_plot pour le graphique afin d'éviter tout conflit
x_plot = np.linspace(-10, 10, 100)
y_plot = x_plot**2
## Redéfinir x et y juste avant le tracé pour garantir l'affichage correct des courbes
x = np.linspace(-10, 10, 100)
y = x**2
## Redéfinir x et y juste avant le tracé pour garantir l'affichage correct des courbes
x = np.linspace(-10, 10, 100)
y = x**2
# Forcer l'affichage de tous les graphiques à la toute fin du script
plt.show()



def e_potentielle (masse, hauteur):
    g = 9.81  # Accélération due à la gravité en m/s^2
    return masse * g * hauteur

# Exemple d'utilisation
masse = 5.0  # en kilogrammes
hauteur = 10.0  # en mètres
energie = e_potentielle(masse, hauteur)
print(f"L'énergie potentielle est de {energie} joules.")




x = 0

if x > 0:
    print(x, "est positif")
elif x == 0:
    print(x, "est nul")
else:
    print(x, "est négatif ")

x=2
y=5

if (x > 0) & (y > x):
    print(x, y, "sont positifs")
elif (x > 0) & (y < 0):
    print(x, "est positif et", y, "est négatif")
elif (x < 0) & (y > 0):
    print(x, "est négatif et", y, "est positif")
else:    print(x, y, "sont négatifs")   

def signe(x):
    if x > 0:
        print (x,"positif")
    elif x == 0:
        print (x,"nul")
    else:
        print (x, "négatif")

    print("Bonjour")
x = 0

print(x)
x += 1

def fimonacci(n):
    a, b = 0, 1
    for _ in range(n):
        yield a
        a, b = b, a + b
for nombre in fimonacci(10):
    print(nombre)

def fimonacci(n):
    a, b = 0, 1
    while a < n:
        yield a
        a, b = b, a + b
for nombre in fimonacci(100):
    print(nombre)

# Structure de données : 

# Liste
liste_1 = [1, 2, 3, 4, 5,7, 35, 84]
ville = ["Paris", "Lyon", "Marseille", "Toulouse", "Bordeaux"]
liste_2 = [liste_1, ville]
liste_3 = []


#  Tuple
tuple_1 = (1, 2, 3, 4, 5)
tuple_2 = ("Paris", "Lyon", "Marseille", "Toulouse", "Bordeaux")
tuple_3 = (tuple_1, tuple_2)    
tuple_4 = ()  # Tuple vide

#  String
prenom = "Alice"

# Indexing
print(ville[0])  # Affiche "Paris"
print(tuple_2[3])  # Affiche "Lyon"
print(ville[-1])  # Affiche "Bordeaux"

#  Slicing
print(ville[1:4])  # Affiche ['Lyon', 'Marseille', 'Toulouse']
print(tuple_2[:3])  # Affiche ('Paris', 'Lyon', 'Marseille')
print(prenom[1:4])  # Affiche "lic"
print(ville[::2])  # Affiche ['Paris', 'Marseille', 'Bordeaux']
print(ville[1:4:2])  # Affiche ['Lyon', 'Toulouse']
print(tuple_2[::2])  # Affiche ('Paris', 'Marseille', 'Bordeaux')
print(tuple_2[::-1])  # Affiche ('Bordeaux', 'Toulouse', 'Marseille', 'Lyon', 'Paris')

ville[0]= "Dublin"
print(ville)  # Affiche ['Dublin', 'Lyon', 'Marseille', 'Toulouse', 'Bordeaux']

ville.append("Nice")
print(ville)  # Affiche ['Dublin', 'Lyon', 'Marseille', 'Toulouse', 'Bordeaux', 'Nice']

ville.insert(2, "Strasbourg")
print(ville)  # Affiche ['Dublin', 'Lyon', 'Strasbourg', 'Marseille', 'Toulouse', 'Bordeaux', 'Nice']

villes_2 = ["Lille", "Nantes", "Rennes", "Montpellier", "Brest"]
ville.extend(villes_2)
print(ville)  # Affiche ['Dublin', 'Lyon', 'Strasbourg', 'Marseille', 'Toulouse', 'Bordeaux', 'Nice', 'Lille', 'Nantes', 'Rennes', 'Montpellier', 'Brest']  

# len(ville)  # Affiche 12
print(len(ville))  # Affiche 12

ville.sort()
print(ville)  # Affiche ['Bordeaux', 'Brest', 'Dublin', 'Lille', 'Lyon', 'Marseille', 'Montpellier', 'Nantes', 'Nice', 'Rennes', 'Strasbourg', 'Toulouse']

ville.sort(reverse=True)
print(ville)  # Affiche ['Toulouse', 'Strasbourg', 'Rennes', 'Nice', 'Nantes', 'Montpellier', 'Marseille', 'Lyon', 'Lille', 'Dublin', 'Brest', 'Bordeaux']

ville.count("Lyon")  # Affiche 1
print(ville.count("Lyon"))  # Affiche 1

if "Belfast" in ville:
    print("Belfast est dans la liste des villes.")
else:
    print("Belfast n'est pas dans la liste des villes.")

for v in ville:
    print(v)

for index , v in enumerate(ville):
    print(f"Index: {index}, Ville: {v}")


    # les dictionnaires
traduction = {"chien": "dog", "chat": "cat", "oiseau": "bird", "poisson": "fish", "cheval": "horse"}

inventaire = {"pommes": 10, "oranges": 5, "bananes": 8, "poires": 12}

dictionnaire_3 = {"traduction": traduction, "inventaire": inventaire}


# import numpy as np

# parametres = {

#     w1 : np .random.rand(3, 300),
#     b1 : np .random.rand(30, 1),
#     w2 : np .random.rand(10, 10),
#     b2 : np .random.rand(10, 1)
# }

inventaire.values()  # Affiche dict_values([10, 5, 8, 12])
print(inventaire.values())  # Affiche dict_values([10, 5, 8, 12])

print(inventaire.keys())  # Affiche dict_keys(['pommes', 'oranges', 'bananes', 'poires'])

print(len(inventaire))  # Affiche dict_items([('pommes', 10), ('oranges', 5), ('bananes', 8), ('poires', 12)])


inventaire["abricots"] = 150
print(inventaire)  # Affiche {'pommes': 10, 'oranges': 5, 'bananes': 8, 'poires': 12, 'abricots': 150}

print (inventaire.get("peche", "Clé non trouvée"))  # Affiche "Clé non trouvée"


def fibonnaci(n):
    a, b = 0, 1
    fib = [a]
    while b < n:
        a, b = b, a + b
        fib.append(a)
    return fib

print(fibonnaci(100))  # Affiche les nombres de Fibonacci inférieurs à 100


classeur = {
    "positif" : [],
    "negatif" : []
}

def trier(classeur, nombre):

    # 

    if nombre > 0:
        classeur["positif"].append(nombre)
    elif nombre < 0:
        classeur["negatif"].append(nombre)
    else:
        print("Le nombre est nul, il n'est pas trié.")

    return classeur


#  tous les carres de 0 a 9
list_12 = []
for i in range(10):
    list_12.append(i**2)
print(list_12)  # Affiche [0, 1, 4, 9, 16, 25, 36, 49, 64, 81]

import time
start_time = time.time()
list_12 = []
for i in range(10000000):
    list_12.append(i**2)

end_time = time.time()
print(f"Temps d'exécution : {end_time - start_time} secondes")

list_13 =[[i for i in range(10)] for j in range(5)]
print(list_13)  # Affiche [[0, 1, 2, 3, 4, 5, 6, 7, 8, 9], [0, 1, 2, 3, 4, 5,

# Dictionnaire de compréhension
dictionnaire = {

}



x=-3
abs_x = abs(x)
print(f"La valeur absolue de {x} est {abs_x}.")  # Affiche "La valeur absolue de -3 est 3."

x = 3.14
round(x)
print(f"Le nombre {x} arrondi est {round(x)}.")  # Affiche "Le nombre 3.14 arrondi est 3."  

liste_14 = [1, 2, 3, 4, 5]
all(liste_14)  # Affiche True


print(all(liste_14))  # Affiche True

x = 10
print (type(x))  # Affiche <class 'int'>

y = 3.14
print(type(y))  # Affiche <class 'float'>
x = str(x)  # Affiche "10"
print(x)  # Affiche "10"
print(type(x))  # Affiche <class 'str'>

type(float(x))  # Affiche <class 'float'>
print(type(float(x)))  # Affiche <class 'float'>


tuple(liste_14)  # Affiche (1, 2, 3, 4, 5)
print(tuple(liste_14))  # Affiche (1, 2, 3, 4, 5)

# input("Entrez votre nom : ")  # Affiche "Entrez votre nom : " et attend une entrée de l'utilisateur
# nom = input("Entrez votre nom : ")  # Affiche "Entrez votre nom : " et stocke l'entrée dans la variable 'nom'
# print(f"Bonjour, {nom}!")  # Affiche "Bonjour, [nom]!" où [nom] est l'entrée de l'utilisateur

message = "la tmperature est de 25 degrés Celsius aujourd'hui a  Clermont-Ferrand"
print(message)  # Affiche le message original

x_temp = 25
ville_nom = "Clermont-Ferrand"

message_formate = "La température est de {} degrés Celsius aujourd'hui à {}".format(x_temp, ville_nom)
print(message_formate)  # Affiche "La température est de 25 degrés Celsius aujourd'hui à Clermont-Ferrand."

message_fstring = f"La température est de {x_temp} degrés Celsius aujourd'hui à {ville_nom}."
print(message_fstring)  # Affiche "La température est de 25 degrés Celsius aujourd'hui à Clermont-Ferrand."




parametres = {
    "W1": np.random.rand(2, 4),
    "b1": np.zeros ((2, 1)),
    "W2": np.random.rand(2, 2),
    "b2": np.zeros ((2, 1))
}

for i in range(1, 3):
    print("couche", i)
    print(parametres["W{}".format(i)])


f = open("fichier.txt", "w")  # Ouvre le fichier en mode écriture

f.write("Bonjour, ceci est un fichier texte.\n")  # Écrit une ligne dans le fichier
f.write("Il contient plusieurs lignes de texte.\n")  # Écrit une autre ligne
f.close()  # Ferme le fichier

f = open("fichier.txt", "r")  # Ouvre le fichier en mode lecture
contenu = f.read()  # Lit le contenu du fichier
print(contenu)  # Affiche le contenu du fichier
f.close()  # Ferme le fichier

with open("fichier.txt", "r") as f:
    contenu = f.read()
    print(contenu)  # Affiche le contenu du fichier




with open("outputs/python_output.txt", "w") as f:
    f.write("=====================================\n")
    f.write("          PYTHON OUTPUT\n")
    f.write("=====================================\n")
    f.write("\n")
    
    for i in range(10):
        f.write("{}^2  ={} \n" .format(i, i**2))
    
    f.write("\n")
    f.write("=====================================\n")




A = np.array([[1, 2, 3, 4], [5, 6, 7, 8]])  # 2x4
B = np.array([[9, 10, 11, 12], [13, 14, 15, 16]])  # 2x4
c = np.hstack((A, B))  # c sera de forme (2, 8), soit 16 éléments

np.array([1, 2, 3])  # Affiche array([1, 2, 3])
print(np.array([1, 2, 3]))  # Affiche [1 2 3]

np.zeros((3, 3))  # Affiche array([[0., 0., 0.], [0., 0., 0.], [0., 0., 0.]])
print(np.zeros((3, 3)))  # Affiche [[0. 0. 0.]
#  [0. 0. 0.]
#  [0. 0. 0.]]

np.random.rand(2, 3)  # Affiche une matrice 2x3 de nombres aléatoires entre 0 et 1
print(np.random.rand(2, 3))  # Affiche une matrice 2x3 de nombres aléatoires entre 0 et 1, par exemple :
# [[0.12345678 0.23456789 0.34567890]
#  [0.45678901 0.56789012 0.67890123]]

C = np.ones((4, 4))  # Affiche array([[1., 1., 1., 1.], [1., 1., 1., 1.], [1., 1., 1., 1.], [1., 1., 1., 1.]])
print(C)  # Affiche [[1. 1. 1. 1.]
#  [1. 1. 1. 1.]
#  [1. 1. 1. 1.]
#  [1. 1. 1. 1.]]

type(C.shape)  # Affiche <class 'tuple'>
print(type(C.shape))  # Affiche <class 'tuple'>

D = np.random.rand(3, 4)  # Affiche une matrice 3x4 de nombres aléatoires entre 0 et 1
print(D)  # Affiche une matrice 3x4 de nombres aléatoires entre 0 et 1, par exemple :
# [[0.12345678 0.23456789 0.34567890 0.45678901]
#  [0.56789012 0.67890123 0.78901234 0.89012345]
#  [0.90123456 0.01234567 0.12345678 0.23456789]]

D = np.full((3, 4), 7, dtype=np.float64)  # Affiche array([[7, 7, 7, 7], [7, 7, 7, 7], [7, 7, 7, 7]])
print(D)  # Affiche [[7 7 7 7]
#  [7 7 7 7]
#  [7 7 7 7]]

np.linspace(0, 1, 5)  # Affiche array([0. , 0.25, 0.5 , 0.75, 1. ])
print(np.linspace(0, 1, 5))  # Affiche [0.   0.25 0.5  0.75 1.  ]

np.arange(0, 10, 2)  # Affiche array([0, 2, 4, 6, 8])
print(np.arange(0, 10, 2))  # Affiche [0 2 4 6 8]

c = np.hstack((A, B))  # Affiche une matrice résultant de la concaténation horizontale de A et B
print(c.shape)  # Affiche une matrice résultant de la concaténation horizontale


c = np.vstack((A, B))  # Affiche une matrice résultant de la concaténation verticale de A et B
print(c.shape)  # Affiche une matrice résultant de la concaténation verticale

np.concatenate((A, B), axis=1)  # Affiche une matrice résultant de la concaténation de A et B le long de l'axe 1 (horizontal)
print(np.concatenate((A, B), axis=1))  # Affiche une matrice résultant de la concaténation de A et B le long de l'axe 1 (horizontal)


E= c.reshape((4, 4))  # Affiche une matrice de forme (4, 4) résultant du remodelage de c
print(E)  # Affiche une matrice de forme (4, 4) résultant du remodelage de c, par exemple :
# [[0.12345678 0.23456789 0.34567890 0.45678901]
#  [0.56789012 0.67890123 0.78901234 0.89012345]
#  [0.90123456 0.01234567 0.12345678 0.23456789]
#  [0.34567890 0.45678901 0.56789012 0.67890123]]

A_shape = A.shape  # Affiche (2, 4)
print(A_shape)  # Affiche (2, 4)
A = A.squeeze()  # Affiche une matrice de forme (2,) résultant de la suppression des dimensions de taille 1 de A
print(A)  # Affiche une matrice de forme (2,) résultant de la suppression des dimensions de taille 1 de A, par exemple :
# [0.12345678 0.23456789]


D.ravel()  # Affiche une matrice aplatie résultant de la conversion de D en un tableau unidimensionnel
print(D.ravel())  # Affiche une matrice aplatie résultant de la conversion de D en un tableau unidimensionnel, par exemple :
# [0.12345678 0.23456789 0.34567890 0.45678901 0.56789012 0.67890123 0.78901234 0.89012345 0.90123456 0.01234567 0.12345678
#  0.23456789]

A = np.array([[1, 2,3], [4, 5, 6], [7, 8, 9]])
print(A)  # Affiche [[1 2 3]
#  [4 5 6]
#  [7 8 9]]

print(A[0, 1])  # Affiche 2
print(A[1, 1])  # Affiche 5

print(A[:, 0])  # Affiche [1 4 7]
print(A[1, :])  # Affiche [4 5 6]
print(A[0:2, 1:3])  # Affiche [[2 3]
#  [5 6]]   

A[:, -2:]

B = np.zeros((4, 4))
B

B[1:3, 1:3] = 1
print(B)  # Affiche [[0. 0. 0. 0.]
#  [0. 1. 1. 0.]
#  [0. 1. 1. 0.]
#  [0. 0. 0. 0.]]

c = np.zeros((5, 5))
C
C[::2, ::2] = 1
print(C)  # Affiche [[1. 0. 1. 0. 1.]
#  [0. 0. 0. 0. 0.]
#  [1. 0. 1. 0. 1.]
#  [0. 0. 0. 0. 0.]
#  [1. 0. 1. 0. 1.]]



#  booléen indexing

A = np.random.randint(0, 10, [5, 5])
print(A)  # Affiche une matrice de forme (3, 5) de nombres entiers aléatoires entre 0 et 9, par exemple :
# [[1 2 3 4 5]
#  [6 7 8 9 0]
#  [1 2 3 4 5]]

A < 5  # Affiche une matrice de booléens de la même forme que A, où chaque élément est True si l'élément correspondant de A est inférieur à 5, et False sinon
print(A < 5)  # Affiche une matrice de booléens de la même forme que A, où chaque élément est True si l'élément correspondant de A est inférieur à 5, et False sinon, par exemple :
# [[ True  True  True  True  True]
#  [False False False False  True]
#  [ True  True  True  True  True]]

A[A<5] = 10  # Affiche une matrice de la même forme que A, où les éléments de A qui sont inférieurs à 5 sont remplacés par 10, et les autres éléments restent inchangés
print(A)  # Affiche une matrice de la même forme que A, où les
# éléments de A qui sont inférieurs à 5 sont remplacés par 10, et les autres éléments restent inchangés, par exemple :
# [[10 10 10 10 10]
#  [ 6  7  8  9 10]
#  [10 10 10 10 10]]



from skimage import data
import matplotlib.pyplot as plt
face = data.astronaut()  # Image couleur exemple
plt.imshow(face)
plt.show()
print(type(face))  # Affiche <class 'numpy.ndarray'>
print(face.shape)  # Affiche la forme de l'image

#  zommer de 1/4 de l'image vers le milieu de la photo
face_zoom = face[192:576, 256:768]
plt.imshow(face_zoom)
plt.show()

def initialisation(m, n):
    X = np.random.rand(m, n)
    X = np.concatenate((X, np.ones((X.shape[0], 1))), axis=1)
    return X
X = initialisation(5, 3)
print(X)  # Affiche une matrice de forme (5, 4) de nombres aléatoires entre 0 et 1, avec une colonne de 1 ajoutée à la fin, par exemple :
# [[0.12345678 0.23456789 0.34567890 1.        ]
#  [0.45678901 0.56789012 0.67890123 1.        ]
#  [0.78901234 0.89012345 0.90123456 1.        ]
#  [0.01234567 0.12345678 0.23456789 1.        ]
#  [0.34567890 0.45678901 0.56789012 1.        ]]


np.random.seed(0)  # Fixe la graine pour la reproductibilité\
A = np.random.randint(0, 10, [2, 3])
print(A)  # Affiche une matrice de forme (2, 3) de nombres entiers aléatoires entre 0 et 9, par exemple :
# [[5 0 3]
#  [3 7 9]]

A.sum()  # Affiche la somme de tous les éléments de A
print(A.sum())  # Affiche la somme de tous les éléments de A, par exemple :
# 27

A.sum(axis=0)  # Affiche une matrice de forme (3,) contenant la somme des éléments de A le long de l'axe 0 (somme des colonnes)
print(A.sum(axis=0))  # Affiche une matrice de forme (3,) contenant la somme des éléments de A le long de l'axe 0 (somme des colonnes), par exemple :
# [8 7 12]
A.sum(axis=1)  # Affiche une matrice de forme (2,) contenant la somme des éléments de A le long de l'axe 1 (somme des lignes)
print(A.sum(axis=1))  # Affiche une matrice de forme (2,) contenant la somme des éléments de A le long de l'axe 1 (somme des lignes), par exemple :
# [8 19]    

A.cumsum()  # Affiche une matrice de la même forme que A, où chaque élément est la somme cumulative des éléments de A jusqu'à cet élément
print(A.cumsum())  # Affiche une matrice de la même forme que A, où chaque élément est la somme cumulative des éléments de A jusqu'à cet élément, par exemple :
# [[ 5  5  8]
#  [11 18 27]]


A.prod()  # Affiche le produit de tous les éléments de A
print(A.prod())  # Affiche le produit de tous les éléments de A, par exemple :
# 0 

A.argmin(axis=0)  # Affiche une matrice de forme (3,) contenant les indices des éléments minimums de A le long de l'axe 0 (indices des minimums de colonnes)
print(A.argmin(axis=0))  # Affiche une matrice de forme (3,) contenant les indices des éléments minimums de A le long de l'axe 0 (indices des minimums de colonnes), par exemple :
# [1 0 0]
A.argmin(axis=1)  # Affiche une matrice de forme (2,) contenant les indices des éléments minimums de A le long de l'axe 1 (indices des minimums de lignes)
print(A.argmin(axis=1))  # Affiche une matrice de forme (2,) contenant les indices des éléments minimums de A le long de l'axe 1 (indices des minimums de lignes), par exemple :
# [1 0] 

np.nanstd(A)  # Affiche l'écart type de A en ignorant les valeurs NaN
print(np.nanstd(A))  # Affiche l'écart type de A en ignorant les valeurs NaN, par exemple :
# 3.1622776601683795

np.nanmean(A)  # Affiche la moyenne de A en ignorant les valeurs NaN
print(np.nanmean(A))  # Affiche la moyenne de A en ignorant les valeurs NaN, par exemple :
# 4.5 

np.nanprod(A)  # Affiche le produit de A en ignorant les valeurs NaN
print(np.nanprod(A))  # Affiche le produit de A en ignorant les valeurs NaN, par exemple :
# 0

np.isnan(A)  # Affiche une matrice de la même forme que A, où chaque élément est True si l'élément correspondant de A est NaN, et False sinon
print(np.isnan(A))  # Affiche une matrice de la même forme que A, où chaque élément est True si l'élément correspondant de A est NaN, et False sinon, par exemple :
# [[False False False]
#  [False False False]] 


plt.figure(figsize=(8, 6))  # Définit la taille de la figure
plt.plot(x_plot, y_plot)  # Trace la courbe des points (x_plot, y_plot)
plt.plot(x_plot, x_plot**3)  # Trace la courbe des points (x_plot, x_plot^3)
plt.title("Courbes de y et x^3")  # Ajoute un titre à la figure
plt.xlabel("x")  # Ajoute un label à l'axe x
plt.ylabel("y")  # Ajoute un label à l'axe y
plt.legend(["y", "x^3"])  # Ajoute une légende pour les courbes
plt.grid()  # Affiche une grille
plt.show()  # Affiche la figure 
plt.savefig("courbes.png")  # Enregistre la figure sous le nom "courbes.png"


fig, ax = plt.subplots()  # Crée une figure et un axe
ax.plot(x_plot, y_plot)  # Trace la courbe des points (x_plot, y_plot)
ax.plot(x_plot, x_plot**3)  # Trace la courbe des points (x_plot, x_plot^3)
ax.set_title("Courbes de y et x^3")  # Ajoute un titre à l'axe
ax.set_xlabel("x")  # Ajoute un label à l'axe x
ax.set_ylabel("y")  # Ajoute un label à l'axe y
ax.legend(["y", "x^3"])  # Ajoute une légende pour les courbes
ax.grid()  # Affiche une grille

plt.show()  # Affiche la figure
# ax.shape n'existe pas pour un seul axe
fig.savefig("courbes.png")  # Enregistre la figure sous le nom "courbes



iris = load_iris()

X = iris.data
y = iris.target
names = list(iris.target_names)

print(f'x contient {X.shape[0]} échantillons et {X.shape[1]} caractéristiques.  ')  # Affiche "x contient 150 échantillons et 4 caractéristiques."
print(f'y contient {y.shape[0]} échantillons.  ')  # Affiche "y contient 150 échantillons."
print(f'Les classes sont : {names}.  ')  # Affiche "Les classes sont : ['setosa', 'versicolor', 'virginica']."
print (f' il y a {np.unique(y).size} classes')
# Affiche "il y a 3 classes"


# Démo IA Python - Classification binaire de sentiment
def demo_classification_binaire():
    from sklearn.feature_extraction.text import TfidfVectorizer
    from sklearn.linear_model import LogisticRegression
    from sklearn.metrics import accuracy_score, roc_auc_score, f1_score
    
    print("=== Démo IA Python (Classification binaire) ===")
    
    # Dataset avec sentiments positifs et négatifs
    donnees_texte = [
        # Positifs (0-14)
        ("Ce produit est excellent", True),
        ("Très satisfait du service", True),
        ("Expérience parfaite", True),
        ("Incroyable qualité", True),
        ("Je recommande vivement", True),
        ("Service rapide et efficace", True),
        ("Application simple et utile", True),
        ("Très bon rapport qualité prix", True),
        ("Support client au top", True),
        ("Je suis content du résultat", True),
        ("Vraiment impressionné", True),
        ("Qualité exceptionnelle", True),
        ("Service impeccable", True),
        ("Je suis ravi", True),
        ("Excellent rapport client", True),
        # Négatifs (15-29)
        ("C'est nul", False),
        ("Très déçu", False),
        ("Mauvaise expérience", False),
        ("Je ne recommande pas", False),
        ("Qualité médiocre", False),
        ("Service lent et frustrant", False),
        ("Application pleine de bugs", False),
        ("Je regrette mon achat", False),
        ("Support inexistant", False),
        ("Très mauvaise qualité", False),
        ("Complètement décevant", False),
        ("Service désastreux", False),
        ("Ne vaut pas le prix", False),
        ("Catastrophique", False),
        ("À éviter absolument", False),
    ]
    
    # Split 80/20: 24 train, 6 test
    donnees_train = []
    donnees_test = []
    
    # 12 positifs en train, 3 en test
    for i in range(15):
        if i % 5 != 4:
            donnees_train.append(donnees_texte[i])
        else:
            donnees_test.append(donnees_texte[i])
    
    # 12 négatifs en train, 3 en test
    for i in range(15, 30):
        if (i - 15) % 5 != 4:
            donnees_train.append(donnees_texte[i])
        else:
            donnees_test.append(donnees_texte[i])
    
    # Vectorisation et entraînement
    X_train_texte = [item[0] for item in donnees_train]
    y_train = np.array([item[1] for item in donnees_train])
    
    X_test_texte = [item[0] for item in donnees_test]
    y_test = np.array([item[1] for item in donnees_test])
    
    # Vectoriser le texte
    vectorizer = TfidfVectorizer(max_features=100, stop_words='french')
    X_train = vectorizer.fit_transform(X_train_texte)
    X_test = vectorizer.transform(X_test_texte)
    
    # Entraîner le modèle
    model = LogisticRegression(random_state=42, max_iter=200)
    model.fit(X_train, y_train)
    
    # Prédictions et métriques
    y_pred = model.predict(X_test)
    y_proba = model.predict_proba(X_test)[:, 1]
    
    accuracy = accuracy_score(y_test, y_pred)
    try:
        auc = roc_auc_score(y_test, y_proba)
    except:
        auc = 0.5
    try:
        f1 = f1_score(y_test, y_pred)
    except:
        f1 = 0.0
    
    print(f"Accuracy : {accuracy:.2%}")
    print(f"AUC      : {auc:.2%}")
    print(f"F1 Score : {f1:.2%}")
    print()
    
    # Prédictions sur des exemples
    exemples = [
        "Le produit est fantastique",
        "Service vraiment mauvais",
        "Globalement satisfaisant",
        "Je suis très déçu"
    ]
    
    for texte in exemples:
        X_exemple = vectorizer.transform([texte])
        prediction = model.predict(X_exemple)[0]
        proba = model.predict_proba(X_exemple)[0]
        
        etiquette = "Positif" if prediction else "Négatif"
        probabilite = proba[1] if prediction else proba[0]
        
        print(f"Texte: '{texte}'")
        print(f"=> Prédiction: {etiquette} (proba: {probabilite:.2%})")
        print()

# Exécuter la démo IA
demo_classification_binaire()


