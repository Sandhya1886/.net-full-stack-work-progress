
import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { NgIf } from '@angular/common';

import { StudentCard } from '../student-card/student-card';
import { students, Student } from '../../student-data';

@Component({
  selector: 'app-students',
  standalone: true,
  imports: [StudentCard, RouterLink, NgIf],
  templateUrl: './students.html',
  styleUrl: './students.css'
})
export class Students implements OnInit {

  allStudents: Student[] = students;

  filteredStudents: Student[] = students;

  department: string = '';

  constructor(private route: ActivatedRoute) {}

  ngOnInit(): void {

    this.route.queryParamMap.subscribe(params => {

      this.department = params.get('department') || '';

      if (this.department) {

        this.filteredStudents = this.allStudents.filter(
          student =>
            student.department.toLowerCase() ===
            this.department.toLowerCase()
        );

      } else {

        this.filteredStudents = this.allStudents;

      }

    });

  }
}
