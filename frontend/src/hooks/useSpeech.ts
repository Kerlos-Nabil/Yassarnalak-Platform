 

  
import { useCallback, useEffect, useRef, useState } from 'react';

export function useSpeech() {
  const [isPlaying, setIsPlaying] = useState(false);
  const timer = useRef<number | undefined>(undefined);

  const stop = useCallback(() => {
    if (typeof window === 'undefined') return;

    window.clearTimeout(timer.current);
    window.speechSynthesis?.cancel();
    setIsPlaying(false);
  }, []);

  const speak = useCallback((text: string) => {
    if (typeof window === 'undefined') return;

    window.clearTimeout(timer.current);
    window.speechSynthesis?.cancel();

    if (!text.trim()) {
      setIsPlaying(false);
      return;
    }

    const synth = window.speechSynthesis;

    if (
      synth &&
      typeof SpeechSynthesisUtterance !== 'undefined'
    ) {
      setIsPlaying(true);

      const utterance = new SpeechSynthesisUtterance(text);
      utterance.lang = 'ar-SA';
      utterance.rate = 0.8;

      utterance.onend = () => {
        window.clearTimeout(timer.current);
        setIsPlaying(false);
      };

      utterance.onerror = () => {
        window.clearTimeout(timer.current);
        setIsPlaying(false);
      };

      synth.speak(utterance);

      timer.current = window.setTimeout(() => {
        synth.cancel();
        setIsPlaying(false);
      }, 10000);
    } else {
      setIsPlaying(false);
    }
  }, []);

  useEffect(() => {
    return () => {
      window.clearTimeout(timer.current);
      window.speechSynthesis?.cancel();
    };
  }, []);

  return { speak, stop, isPlaying };
}
