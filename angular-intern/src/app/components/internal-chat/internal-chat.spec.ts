import { ComponentFixture, TestBed } from '@angular/core/testing';

import { InternalChat } from './internal-chat';

describe('InternalChat', () => {
  let component: InternalChat;
  let fixture: ComponentFixture<InternalChat>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [InternalChat],
    }).compileComponents();

    fixture = TestBed.createComponent(InternalChat);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
