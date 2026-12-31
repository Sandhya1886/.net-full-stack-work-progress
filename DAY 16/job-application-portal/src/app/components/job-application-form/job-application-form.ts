import { Component } from '@angular/core';
import {
  FormBuilder,
  FormGroup,
  ReactiveFormsModule,
  Validators
} from '@angular/forms';
import { Router } from '@angular/router';

import { ApplicationService } from '../../services/application';
import { ageValidator } from '../../validators/age.validator';
import { nameValidator } from '../../validators/name.validator';
import { usernameValidator } from '../../validators/username.validator';
import { emailDomainValidator } from '../../validators/email-domain.validator';
import { passwordStrengthValidator } from '../../validators/password-strength.validator';
import { passwordMatchValidator } from '../../validators/password-match.validator';

@Component({
  selector: 'app-job-application-form',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './job-application-form.html',
  styleUrl: './job-application-form.css'
})
export class JobApplicationForm {
  applicationForm: FormGroup;

  constructor(
    private fb: FormBuilder,
    private applicationService: ApplicationService,
    private router: Router
  ) {
    this.applicationForm = this.fb.group(
      {
        name: ['', [Validators.required, nameValidator]],
        username: ['', [Validators.required, usernameValidator]],
        email: ['', [Validators.required, emailDomainValidator]],
        age: ['', [Validators.required, ageValidator]],
        position: ['', Validators.required],
        qualification: ['', Validators.required],
        password: ['', [Validators.required, passwordStrengthValidator]],
        confirmPassword: ['', Validators.required]
      },
      { validators: passwordMatchValidator }
    );
  }

  submitApplication(): void {
    if (this.applicationForm.invalid) {
      this.applicationForm.markAllAsTouched();
      return;
    }

    const { confirmPassword, password, ...application } =
      this.applicationForm.value;

    this.applicationService.addApplication(application);

    alert('Application submitted successfully!');
    this.applicationForm.reset();
    this.router.navigate(['/applications']);
  }
}