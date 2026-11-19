import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Okvir } from './okvir';

describe('Okvir', () => {
  let component: Okvir;
  let fixture: ComponentFixture<Okvir>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Okvir],
    }).compileComponents();

    fixture = TestBed.createComponent(Okvir);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
