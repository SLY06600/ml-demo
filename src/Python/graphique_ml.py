import numpy as np
import matplotlib.pyplot as plt
from mpl_toolkits.mplot3d import Axes3D
from sklearn.datasets import load_iris
from sklearn.linear_model import LogisticRegression
from sklearn.model_selection import learning_curve, train_test_split
from sklearn.preprocessing import StandardScaler
from sklearn.pipeline import make_pipeline


def creer_graphique_machine_learning(sortie: str = "graphique_ml.png") -> None:
    iris = load_iris()
    x = iris.data
    y = iris.target

    x_train, _, y_train, _ = train_test_split(
        x,
        y,
        test_size=0.2,
        random_state=42,
        stratify=y,
    )

    modele = make_pipeline(
        StandardScaler(),
        LogisticRegression(max_iter=2000, multi_class="auto", random_state=42),
    )

    tailles, scores_train, scores_validation = learning_curve(
        modele,
        x_train,
        y_train,
        train_sizes=np.linspace(0.2, 1.0, 8),
        cv=5,
        scoring="accuracy",
        n_jobs=-1,
        shuffle=True,
        random_state=42,
    )

    moyenne_train = scores_train.mean(axis=1)
    ecart_train = scores_train.std(axis=1)
    moyenne_validation = scores_validation.mean(axis=1)
    ecart_validation = scores_validation.std(axis=1)

    plt.style.use("seaborn-v0_8-whitegrid")
    fig, ax = plt.subplots(figsize=(9, 5.5))

    ax.plot(tailles, moyenne_train, "o-", label="Accuracy entraînement")
    ax.fill_between(
        tailles,
        moyenne_train - ecart_train,
        moyenne_train + ecart_train,
        alpha=0.15,
    )

    ax.plot(tailles, moyenne_validation, "s-", label="Accuracy validation")
    ax.fill_between(
        tailles,
        moyenne_validation - ecart_validation,
        moyenne_validation + ecart_validation,
        alpha=0.15,
    )

    ax.set_title("Courbe d'apprentissage - Régression logistique (Iris)")
    ax.set_xlabel("Nombre d'exemples d'entraînement")
    ax.set_ylabel("Accuracy")
    ax.set_ylim(0.7, 1.05)
    ax.legend(loc="lower right")
    fig.tight_layout()

    fig.savefig(sortie, dpi=200)
    plt.close(fig)


def creer_graphique_fonction_cout(sortie: str = "graphique_fonction_cout.png") -> None:
    """
    Crée un graphique de fonction coût J(a,b) avec deux visualisations :
    - Fonction coût non normalisée
    - Fonction coût normalisée
    """
    # Créer une grille de points pour a et b
    a = np.linspace(0.001, 0.057, 300)
    b = np.linspace(0, 1, 300)
    A, B = np.meshgrid(a, b)
    
    # Fonction coût non normalisée (forme elliptique/diagonale)
    # Simule une fonction quadratique avec dépendance forte entre a et b
    J_non_norm = 8.0 + 0.5 * (A - 0.029)**2 / 0.0003 + 0.8 * (B - 0.5)**2 - 0.6 * (A - 0.029) * (B - 0.5) / 0.05
    
    # Fonction coût normalisée (forme circulaire)
    # Après normalisation, la dépendance est réduite
    J_norm = ((A - 0.5)**2 + (B - 0.5)**2) * 2.5 + 0.2
    
    # Créer la figure avec deux sous-graphiques
    fig, (ax1, ax2) = plt.subplots(1, 2, figsize=(14, 6))
    
    # Graphique 1 : Fonction coût non normalisée
    contour1 = ax1.contourf(A, B, J_non_norm, levels=50, cmap='viridis')
    contour_lines1 = ax1.contour(A, B, J_non_norm, levels=15, colors='black', linewidths=0.5, alpha=0.3)
    ax1.plot(0.029, 0.5, 'ro', markersize=8, label='Minimum')
    ax1.set_xlabel('pente a', fontsize=11)
    ax1.set_ylabel('ordonnée b', fontsize=11)
    ax1.set_title('Fonction coût non normalisée J(a,b)', fontsize=12, fontweight='bold')
    ax1.set_xlim(0, 0.057)
    ax1.set_ylim(0, 1)
    cbar1 = plt.colorbar(contour1, ax=ax1)
    cbar1.set_label('Coût J', rotation=270, labelpad=20)
    
    # Graphique 2 : Fonction coût normalisée
    contour2 = ax2.contourf(A, B, J_norm, levels=50, cmap='viridis')
    contour_lines2 = ax2.contour(A, B, J_norm, levels=15, colors='black', linewidths=0.5, alpha=0.3)
    ax2.plot(0.5, 0.5, 'ro', markersize=8, label='Minimum')
    ax2.set_xlabel('pente a', fontsize=11)
    ax2.set_ylabel('ordonnée b', fontsize=11)
    ax2.set_title('Fonction coût normalisée J(a,b)', fontsize=12, fontweight='bold')
    ax2.set_xlim(0, 1)
    ax2.set_ylim(0, 1)
    cbar2 = plt.colorbar(contour2, ax=ax2)
    cbar2.set_label('Coût J', rotation=270, labelpad=20)
    
    plt.tight_layout()
    fig.savefig(sortie, dpi=200, bbox_inches='tight')
    plt.close(fig)


def creer_graphique_fonction_cout_3d(sortie: str = "graphique_fonction_cout_3d.png") -> None:
    """
    Crée un graphique 3D de la fonction coût J(x, y) avec une surface colorée
    """
    # Créer une grille de points
    x = np.linspace(0, 1, 150)
    y = np.linspace(0, 1, 150)
    X, Y = np.meshgrid(x, y)
    
    # Fonction coût complexe avec plusieurs minima et maxima locaux
    # Combinaison de fonctions pour créer une surface intéressante
    Z = (np.sin(5 * X) * np.cos(5 * Y) * 2 + 
         (X - 0.3)**2 * 8 + 
         (Y - 0.5)**2 * 8 +
         np.sin(3 * X + 2 * Y) * 1.5 -
         np.exp(-((X - 0.7)**2 + (Y - 0.3)**2) / 0.05) * 4)
    
    # Créer la figure 3D
    fig = plt.figure(figsize=(12, 9))
    ax = fig.add_subplot(111, projection='3d')
    
    # Créer la surface avec maillage
    surf = ax.plot_surface(X, Y, Z, cmap='jet', 
                           linewidth=0.3, 
                           edgecolors='gray',
                           alpha=0.9,
                           antialiased=True,
                           rstride=2, cstride=2)
    
    # Trouver et marquer le minimum global approximatif
    min_idx = np.unravel_index(np.argmin(Z), Z.shape)
    min_x, min_y, min_z = X[min_idx], Y[min_idx], Z[min_idx]
    ax.scatter([min_x], [min_y], [min_z], color='black', s=100, marker='+', linewidths=3)
    
    # Configuration des axes
    ax.set_xlabel('X', fontsize=10, labelpad=8)
    ax.set_ylabel('Y', fontsize=10, labelpad=8)
    ax.set_zlabel('J(X, Y)', fontsize=10, labelpad=8)
    
    # Définir les limites
    ax.set_xlim(0, 1)
    ax.set_ylim(0, 1)
    
    # Angle de vue
    ax.view_init(elev=25, azim=45)
    
    # Grille
    ax.grid(True, linestyle=':', alpha=0.5)
    
    # Barre de couleur
    fig.colorbar(surf, ax=ax, shrink=0.5, aspect=10, pad=0.1)
    
    plt.tight_layout()
    fig.savefig(sortie, dpi=200, bbox_inches='tight')
    plt.close(fig)


if __name__ == "__main__":
    creer_graphique_machine_learning()
    print("Graphique généré : graphique_ml.png")
    
    creer_graphique_fonction_cout()
    print("Graphique fonction coût généré : graphique_fonction_cout.png")
    
    creer_graphique_fonction_cout_3d()
    print("Graphique fonction coût 3D généré : graphique_fonction_cout_3d.png")