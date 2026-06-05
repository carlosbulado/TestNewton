export interface GameEntity {
  id: number;
  title: string;
  studio: string;
  genre: string;
  platform: string;
  releaseDate: string;
  price: number;
  isMultiplayer: boolean;
  description: string;
}

export interface GameBrowserList {
  games: GameEntity[];
  platforms: string[];
  totalCount: number;
  filteredCount: number;
}

export type GameSort = 'title' | 'releaseDate' | 'price';
