import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Report } from '../reports-resolver';

@Component({
  imports: [RouterLink],
  selector: 'app-reports',
  templateUrl: './reports.html',
})
export class Reports {
  readonly reports = inject(ActivatedRoute).snapshot.data['reportData'] as Report[];
}
