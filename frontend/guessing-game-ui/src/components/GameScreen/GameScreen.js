import React, { useState, useEffect } from 'react';
import axios from 'axios';
import './GameScreen.css';

// Configuração do Axios para se comunicar com a API
const api = axios.create({
  baseURL: 'http://localhost:5080/api'
});

function GameScreen() {
  const [guess, setGuess] = useState('');
  const [message, setMessage] = useState('Digite um número e tente a sorte!');
  const [isGameOver, setIsGameOver] = useState(false);
  
  // Estados para a animação
  const [isLoading, setIsLoading] = useState(false);
  const [animatedNumber, setAnimatedNumber] = useState('?');

  // Efeito para a animação da "roleta"
  useEffect(() => {
    let interval;
    if (isLoading) {
      interval = setInterval(() => {
        setAnimatedNumber(Math.floor(Math.random() * 100) + 1);
      }, 70); // Muda o número a cada 70ms
    }
    // Limpa o intervalo quando o efeito termina
    return () => clearInterval(interval);
  }, [isLoading]);
  
  const handleGuessSubmit = async (event) => {
    event.preventDefault();
    if (!guess) return;

    setIsLoading(true);
    setMessage(''); // Limpa a mensagem anterior

    // Simula a animação por 2 segundos antes de chamar a API
    setTimeout(async () => {
      try {
        const response = await api.post('/game/guess', { number: parseInt(guess) });
        setMessage(response.data.message);
        setIsGameOver(response.data.isCorrect);
      } catch (error) {
        setMessage('Erro ao se comunicar com o servidor.');
        console.error(error);
      } finally {
        setIsLoading(false);
        setGuess('');
      }
    }, 2000); // Duração da animação
  };

  const handleNewGame = async () => {
    try {
      await api.post('/game/start');
      setMessage('Novo jogo iniciado! Boa sorte.');
      setIsGameOver(false);
      setGuess('');
      setAnimatedNumber('?');
    } catch (error) {
        setMessage('Erro ao iniciar um novo jogo.');
    }
  };

  return (
    <div className="card">
      <div className="result-area">
        {isLoading ? (
          <div className="roulette">{animatedNumber}</div>
        ) : (
          <p className="message-text">{message}</p>
        )}
      </div>
      
      {isGameOver ? (
        <button className="button" onClick={handleNewGame}>Jogar Novamente</button>
      ) : (
        <form onSubmit={handleGuessSubmit} className="game-form">
          <input
            type="number"
            value={guess}
            onChange={(e) => setGuess(e.target.value)}
            min="1"
            max="100"
            placeholder="Seu palpite"
            className="game-input"
            disabled={isLoading}
            required
          />
          <button type="submit" className="button" disabled={isLoading}>
            Adivinhar
          </button>
        </form>
      )}
    </div>
  );
}

export default GameScreen;