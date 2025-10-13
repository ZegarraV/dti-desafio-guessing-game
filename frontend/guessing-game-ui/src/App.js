import React, { useState } from 'react';
import StartScreen from './components/StartScreen/StartScreen';
import GameScreen from './components/GameScreen/GameScreen';

function App() {
  const [isGameStarted, setIsGameStarted] = useState(false);

  const handleStartGame = () => {
    setIsGameStarted(true);
  };

  return (
    <div className="App">
      {isGameStarted ? (
        <GameScreen />
      ) : (
        <StartScreen onStart={handleStartGame} />
      )}
    </div>
  );
}

export default App;