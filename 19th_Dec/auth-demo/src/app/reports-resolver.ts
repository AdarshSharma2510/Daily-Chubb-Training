import { ResolveFn } from '@angular/router';

export interface Report {
  name: string;
  period: string;
  status: string;
}

export const reportsResolver: ResolveFn<Report[]> = () => [
  { name: 'Monthly payroll summary', period: 'December 2026', status: 'Ready' },
  { name: 'Department totals', period: 'December 2026', status: 'Ready' },
];
