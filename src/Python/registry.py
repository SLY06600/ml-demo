"""Registry centralisé pour gérer les composants"""
from typing import Dict, Callable, Optional, List
from .models import BaseMachineLearningModel
from .graphics import BaseGraphique

class ComponentRegistry:
    """Registry pour enregistrer et gérer les composants (graphiques, modèles ML)"""
    
    _graphiques: Dict[str, Callable[[], BaseGraphique]] = {}
    _modeles: Dict[str, Callable[[], BaseMachineLearningModel]] = {}
    
    @classmethod
    def register_graphique(cls, key: str, factory: Callable[[], BaseGraphique]) -> None:
        """Enregistre un graphique"""
        cls._graphiques[key] = factory
        print(f"✓ Graphique enregistré: {key}")
    
    @classmethod
    def register_modele(cls, key: str, factory: Callable[[], BaseMachineLearningModel]) -> None:
        """Enregistre un modèle ML"""
        cls._modeles[key] = factory
        print(f"✓ Modèle ML enregistré: {key}")
    
    @classmethod
    def get_graphiques_disponibles(cls) -> List[str]:
        """Retourne la liste des graphiques enregistrés"""
        return list(cls._graphiques.keys())
    
    @classmethod
    def get_modeles_disponibles(cls) -> List[str]:
        """Retourne la liste des modèles ML enregistrés"""
        return list(cls._modeles.keys())
    
    @classmethod
    def create_graphique(cls, key: str) -> Optional[BaseGraphique]:
        """Crée une instance d'un graphique"""
        if key in cls._graphiques:
            return cls._graphiques[key]()
        return None
    
    @classmethod
    def create_modele(cls, key: str) -> Optional[BaseMachineLearningModel]:
        """Crée une instance d'un modèle ML"""
        if key in cls._modeles:
            return cls._modeles[key]()
        return None
    
    @classmethod
    def afficher_rapport(cls) -> None:
        """Affiche un rapport des composants enregistrés"""
        print("\n=== Composants Enregistrés ===\n")
        
        if cls._graphiques:
            print("📊 GRAPHIQUES:")
            for key in cls._graphiques.keys():
                print(f"  • {key}")
        
        if cls._modeles:
            print("\n🤖 MODÈLES ML:")
            for key in cls._modeles.keys():
                print(f"  • {key}")
        
        print()
    
    @classmethod
    def executer_tous_les_graphiques(cls) -> None:
        """Exécute tous les graphiques enregistrés"""
        print("\n🎨 GÉNÉRATION DE TOUS LES GRAPHIQUES...\n")
        for key in cls._graphiques.keys():
            try:
                graphique = cls.create_graphique(key)
                if graphique:
                    path = graphique.generer()
                    print(f"✓ {graphique.nom} généré: {path}")
            except Exception as ex:
                print(f"✗ Erreur lors de la génération de {key}: {ex}")
    
    @classmethod
    def executer_tous_les_modeles(cls) -> None:
        """Exécute tous les modèles ML enregistrés"""
        print("\n🤖 EXÉCUTION DE TOUS LES MODÈLES ML...\n")
        for key in cls._modeles.keys():
            try:
                modele = cls.create_modele(key)
                if modele:
                    print(f"\n--- {modele.nom} ({modele.type_probleme}) ---")
                    modele.executer()
            except Exception as ex:
                print(f"✗ Erreur lors de l'exécution de {key}: {ex}")
