import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Prijava } from './prijava';

describe('Prijava', () => {
  let component: Prijava;
  let fixture: ComponentFixture<Prijava>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Prijava],
    }).compileComponents();

    fixture = TestBed.createComponent(Prijava);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
