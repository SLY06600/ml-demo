"""Configuration centralisée du projet"""
import os
from pathlib import Path

class AppConfig:
    """Configuration globale de l'application"""
    
    # Chemins
    ROOT_PATH = Path(__file__).parent.parent.parent
    OUTPUT_PATH = ROOT_PATH / "outputs"
    TEMP_PATH = ROOT_PATH / "temp"
    DOCS_PATH = ROOT_PATH / "docs"
    
    # Créer les répertoires s'ils n'existent pas
    @classmethod
    def initialize(cls):
        """Initialise les chemins nécessaires"""
        for path in [cls.OUTPUT_PATH, cls.TEMP_PATH, cls.DOCS_PATH]:
            path.mkdir(parents=True, exist_ok=True)
            print(f"✓ Répertoire assuré: {path}")
    
    @classmethod
    def resolve_path(cls, filename: str, subfolder: str = None) -> Path:
        """Résout le chemin complet pour un fichier"""
        if subfolder:
            path = cls.OUTPUT_PATH / subfolder
        else:
            path = cls.OUTPUT_PATH
        
        path.mkdir(parents=True, exist_ok=True)
        return path / filename
    
    @classmethod
    def get_output_path(cls, filename: str = "") -> Path:
        """Obtient le chemin de sortie"""
        if filename:
            return cls.OUTPUT_PATH / filename
        return cls.OUTPUT_PATH
