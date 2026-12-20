export interface EpisodeTypes {
  id: number;
  name: string;
  season: number;
  number: number;
  runtime: number | null;
  airdate: string | null;
  summary: string | null;
  image: {
    medium: string;
    original: string;
  } | null;
}
