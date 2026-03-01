"""Classes abstraites pour les modèles de Machine Learning"""
from abc import ABC, abstractmethod
from typing import Dict, Any

class BaseMachineLearningModel(ABC):
    """Classe de base pour tous les modèles ML"""
    
    def __init__(self, nom: str, description: str = ""):
        self.nom = nom
        self.description = description
        self.type_probleme = "Classification"  # À surcharger
        self.metrics = {}
    
    @abstractmethod
    def executer(self) -> None:
        """Exécute l'entraînement et l'évaluation du modèle"""
        pass
    
    def afficher_rapport(self) -> None:
        """Affiche un rapport du modèle"""
        print(f"\n=== {self.nom} ===")
        print(f"Type: {self.type_probleme}")
        print(f"Description: {self.description}")
        
        if self.metrics:
            print("\nMétriques:")
            for key, value in self.metrics.items():
                if isinstance(value, float):
                    print(f"  {key}: {value:.4f}")
                else:
                    print(f"  {key}: {value}")
    
    def __str__(self) -> str:
        return f"{self.nom} ({self.type_probleme})"
    
    def __repr__(self) -> str:
        return f"<{self.__class__.__name__}: {self.nom}>"
