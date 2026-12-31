
export interface ShowImage {
  medium: string | null;
  original: string | null;
}

export interface Rating {
  average: number | null;
}

export interface Show {
  id: number;
  name: string;
  language: string | null;
  genres: string[];
  rating: Rating | null;
  runtime: number | null;
  status: string | null;
  premiered: string | null;
  officialSite: string | null;
  image: ShowImage | null;
  summary: string | null;
}

export interface SearchResult {
  score: number;
  show: Show;
}

export interface Episode {
  id: number;
  name: string;
  season: number;
  number: number | null;
  runtime: number | null;
  airdate: string | null;
  summary: string | null;
  image: ShowImage | null;
}
