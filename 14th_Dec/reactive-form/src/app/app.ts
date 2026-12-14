import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { ReactiveEmployee } from './reactive-employee/reactive-employee';

@Component({
  imports: [RouterOutlet, ReactiveEmployee],
  selector: 'app-root',
  styleUrl: './app.css',
  templateUrl: './app.html',
})
export class App {
  protected readonly title = signal('reactive-form');
}
