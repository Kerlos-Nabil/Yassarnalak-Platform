import { motion, useReducedMotion } from 'framer-motion';
import { SparklesIcon, StarIcon } from 'lucide-react';

interface ConfettiPiece {
  id: number;
  left: string;
  size: number;
  color: string;
  delay: number;
  duration: number;
  driftX: number;
  rotateEnd: number;
  shape: 'ribbon' | 'dot' | 'star';
}

const CONFETTI_COLORS = [
  '#FFD166', // kid-sun
  '#6EC1E4', // kid-sky
  '#8ED6B5', // kid-mint
  '#FF8A7A', // kid-coral
  '#1F6F7C', // primary
];

const CONFETTI_PIECES: ConfettiPiece[] = Array.from({ length: 24 }, (_, idx) => ({
  id: idx,
  left: `${4 + ((idx * 37) % 92)}%`,
  size: 8 + (idx % 3) * 3,
  color: CONFETTI_COLORS[idx % CONFETTI_COLORS.length],
  delay: (idx % 8) * 0.09,
  duration: 2.1 + (idx % 4) * 0.35,
  driftX: ((idx % 2 === 0 ? 1 : -1) * (16 + (idx % 5) * 10)),
  rotateEnd: (idx % 2 === 0 ? 1 : -1) * (180 + (idx % 4) * 90),
  shape: idx % 5 === 0 ? 'star' : idx % 3 === 0 ? 'dot' : 'ribbon',
}));

const TWINKLE_SPARKLES = [
  { top: '12%', left: '10%', delay: 0.1, color: '#FFD166', size: 18 },
  { top: '18%', left: '86%', delay: 0.35, color: '#6EC1E4', size: 16 },
  { top: '34%', left: '16%', delay: 0.55, color: '#8ED6B5', size: 14 },
  { top: '30%', left: '80%', delay: 0.25, color: '#FF8A7A', size: 18 },
  { top: '52%', left: '8%', delay: 0.7, color: '#FFD166', size: 15 },
  { top: '54%', left: '90%', delay: 0.45, color: '#1F6F7C', size: 14 },
];

interface CelebrationBurstProps {
  stars: number;
}

export function CelebrationBurst({ stars }: CelebrationBurstProps) {
  const reduceMotion = useReducedMotion();

  if (reduceMotion) {
    return null;
  }

  const pieceCount = stars >= 3 ? 24 : stars === 2 ? 18 : 12;

  return (
    <div
      aria-hidden="true"
      className="pointer-events-none absolute inset-0 overflow-hidden"
    >
      {CONFETTI_PIECES.slice(0, pieceCount).map((piece) => (
        <motion.span
          key={piece.id}
          initial={{ y: -24, x: 0, opacity: 0, rotate: 0, scale: 0.6 }}
          animate={{
            y: [0, 140, 320],
            x: [0, piece.driftX * 0.6, piece.driftX],
            opacity: [0, 1, 1, 0],
            rotate: [0, piece.rotateEnd * 0.5, piece.rotateEnd],
            scale: [0.6, 1, 0.9],
          }}
          transition={{
            duration: piece.duration,
            delay: piece.delay,
            ease: [0.22, 1, 0.36, 1],
          }}
          style={{ left: piece.left, top: '-12px' }}
          className="absolute inline-flex items-center justify-center"
        >
          {piece.shape === 'star' ? (
            <StarIcon
              style={{ width: piece.size + 4, height: piece.size + 4, color: piece.color, fill: piece.color }}
            />
          ) : piece.shape === 'dot' ? (
            <span
              className="block rounded-full"
              style={{
                width: piece.size,
                height: piece.size,
                backgroundColor: piece.color,
              }}
            />
          ) : (
            <span
              className="block rounded-sm"
              style={{
                width: piece.size * 0.65,
                height: piece.size * 1.45,
                backgroundColor: piece.color,
              }}
            />
          )}
        </motion.span>
      ))}

      {TWINKLE_SPARKLES.map((sparkle, idx) => (
        <motion.span
          key={idx}
          initial={{ opacity: 0, scale: 0.4, rotate: -15 }}
          animate={{
            opacity: [0, 0.95, 0.35, 0.9, 0],
            scale: [0.4, 1.15, 0.85, 1.05, 0.6],
            rotate: [-15, 10, -5, 15, 0],
          }}
          transition={{
            duration: 2.2,
            delay: sparkle.delay,
            repeat: 1,
            ease: 'easeInOut',
          }}
          style={{ top: sparkle.top, left: sparkle.left }}
          className="absolute"
        >
          <SparklesIcon
            style={{ width: sparkle.size, height: sparkle.size, color: sparkle.color }}
          />
        </motion.span>
      ))}
    </div>
  );
}
