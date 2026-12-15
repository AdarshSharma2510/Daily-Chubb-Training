import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { Rxjs } from './rxjs/rxjs'; 

@Component({
  imports: [RouterOutlet, Rxjs],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('Rxjs-Excercise');
}
