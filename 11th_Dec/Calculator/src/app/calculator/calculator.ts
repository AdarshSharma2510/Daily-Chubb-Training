
import { Component } from '@angular/core';
import { CalculatorService } from '../calculator';

@Component({
  selector: 'app-calculator',
  standalone: true,
  imports: [],
  templateUrl: './calculator.html',
  styleUrl: './calculator.css'
})
export class Calculator {

  result: number | string = '';

  constructor(private calcService: CalculatorService) {}

  add() {
    this.result = this.calcService.add(3, 4);
  }

  sub() {
    this.result = this.calcService.sub(3, 4);
  }

  mul() {
    this.result = this.calcService.mul(3, 4);
  }

  div() {
    this.result = this.calcService.div(3, 4);
  }

}
