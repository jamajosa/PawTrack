export interface Cat {
  id: number;
  name: string;
  weightInKg: number;
  birthDate: Date | null;
  createdAt: Date;
  consumingRates: [];
  emoji?: string;
}
