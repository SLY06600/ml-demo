"""
Package MachineLearning - Organised application for ML, Graphics and Utilities
"""

__version__ = "1.0.0"
__author__ = "ML Team"

from .config import AppConfig
from .models import BaseMachineLearningModel
from .graphics import BaseGraphique

__all__ = [
    'AppConfig',
    'BaseMachineLearningModel', 
    'BaseGraphique',
]
