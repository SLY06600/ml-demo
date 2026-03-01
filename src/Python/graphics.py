"""Classes abstraites pour les graphiques et visualisations"""
from abc import ABC, abstractmethod
from pathlib import Path

class BaseGraphique(ABC):
    """Classe de base pour tous les graphiques"""
    
    def __init__(self, nom: str, description: str = ""):
        self.nom = nom
        self.description = description
        self.output_path = None
    
    @abstractmethod
    def generer(self, output_path: str = None) -> str:
        """
        Génère le graphique et retourne le chemin du fichier créé
        
        Args:
            output_path: Chemin optionnel pour la sortie
            
        Returns:
            Chemin du fichier généré
        """
        pass
    
    def afficher_info(self) -> None:
        """Affiche les informations du graphique"""
        print(f"\n📊 {self.nom}")
        print(f"   Description: {self.description}")
        if self.output_path:
            print(f"   Sortie: {self.output_path}")
    
    def __str__(self) -> str:
        return f"{self.nom}"
    
    def __repr__(self) -> str:
        return f"<{self.__class__.__name__}: {self.nom}>"
