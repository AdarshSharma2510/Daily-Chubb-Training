import { Component } from '@angular/core';
import { Library } from './library/library';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [Library],
  templateUrl: './app.html'
})
export class App {}