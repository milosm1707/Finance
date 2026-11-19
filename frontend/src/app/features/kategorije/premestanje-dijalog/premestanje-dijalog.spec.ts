import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PremestanjeDijalog } from './premestanje-dijalog';

describe('PremestanjeDijalog', () => {
  let component: PremestanjeDijalog;
  let fixture: ComponentFixture<PremestanjeDijalog>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PremestanjeDijalog],
    }).compileComponents();

    fixture = TestBed.createComponent(PremestanjeDijalog);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
