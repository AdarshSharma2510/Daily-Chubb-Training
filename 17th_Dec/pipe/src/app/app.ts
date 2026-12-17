import { Component } from '@angular/core';

import {
  UpperCasePipe,
  LowerCasePipe,
  TitleCasePipe,
  CurrencyPipe,
  DatePipe,
  DecimalPipe,
  PercentPipe,
  JsonPipe,
  SlicePipe
} from '@angular/common';

import { MaskPipe } from './mask-pipe';

@Component({
  selector: 'app-root',
  imports: [
    UpperCasePipe,
    LowerCasePipe,
    TitleCasePipe,
    CurrencyPipe,
    DatePipe,
    DecimalPipe,
    PercentPipe,
    JsonPipe,
    SlicePipe,
    MaskPipe
  ],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App {

  name = 'rahul sharma';

  salary = 50000;

  joiningDate = new Date(2026, 11, 17);

  performance = 0.85;

  rating = 4.56789;

  employee = {
    id: 101,
    name: 'Rahul Sharma',
    department: 'IT'
  };

}