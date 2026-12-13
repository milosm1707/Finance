import { ComponentFixture, TestBed } from '@angular/core/testing';

import { Grafikon } from './grafikon';

describe('Grafikon', () => {
  let component: Grafikon;
  let fixture: ComponentFixture<Grafikon>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [Grafikon],
    }).compileComponents();

    fixture = TestBed.createComponent(Grafikon);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
