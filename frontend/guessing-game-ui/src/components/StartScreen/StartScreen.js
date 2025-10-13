import React from 'react';
import './StartScreen.css';

function StartScreen({ onStart }) {
  return (
    <div className="card">
      <h1 className="title">Jogo Adivinhe o Número</h1>
      <p className="explanation">
        O computador escolheu um número secreto entre 1 e 100.
        Sua missão é descobrir qual é!
      </p>
      <button className="button" onClick={onStart}>
        Começar
      </button>
    </div>
  );
}

export default StartScreen;