import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-todos',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './todos.component.html'
})
export class TodosComponent {
  todos = [
    { id: 1, title: 'Learn Angular', isDone: false },
    { id: 2, title: 'Build API', isDone: true }
  ];
}
