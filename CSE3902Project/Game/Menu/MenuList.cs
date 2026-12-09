using System.Collections.Generic;
using CSE3902Project.Game.Graphics;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace CSE3902Project.Game.Menu;

/// A column of menu lines with a heart pointing at the picked one.
/// Up/Down (or W/S) moves, Enter picks, and the mouse can hover and click too.
public class MenuList
{
    private const int Spacing = 46;
    private const int ClickPadding = 24;
    private const int ItemHeight = 40;
    private const int CursorGap = 10;

    private readonly List<MenuItem> _items = new List<MenuItem>();
    private readonly Sprite _cursor;
    private readonly int _centerX;
    private readonly int _top;
    private int _selected;

    public MenuList(int centerX, int top)
    {
        _centerX = centerX;
        _top = top;

        _cursor = HudSpriteFactory.Instance.CreateHeart();
        _cursor.Scale = new Vector2(0.5f);
    }

    public void Add(MenuItem item)
    {
        _items.Add(item);
    }

    public void Update()
    {
        if (_items.Count == 0)
        {
            return;
        }

        if (MenuInput.WasPressed(Keys.Up) || MenuInput.WasPressed(Keys.W))
        {
            _selected = (_selected - 1 + _items.Count) % _items.Count;
        }

        if (MenuInput.WasPressed(Keys.Down) || MenuInput.WasPressed(Keys.S))
        {
            _selected = (_selected + 1) % _items.Count;
        }

        //hovering with the mouse picks a line too
        if (MenuInput.MouseMoved)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (GetBounds(i).Contains(MenuInput.MousePosition))
                {
                    _selected = i;
                }
            }
        }

        if (MenuInput.WasPressed(Keys.Enter))
        {
            _items[_selected].Select();
            return;
        }

        if (MenuInput.LeftClicked)
        {
            for (int i = 0; i < _items.Count; i++)
            {
                if (GetBounds(i).Contains(MenuInput.MousePosition))
                {
                    _items[i].Select();
                    return;
                }
            }
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            Rectangle bounds = GetBounds(i);
            bool isSelected = i == _selected;
            Color color = isSelected ? MenuStyle.Gold : MenuStyle.LightText;

            TextCreator.DrawCenteredMenuText(_items[i].Text, _centerX, bounds.Y, spriteBatch, color);

            if (isSelected)
            {
                Vector2 cursorPosition = new Vector2(bounds.Left - CursorGap, bounds.Y + 9);
                _cursor.Draw(spriteBatch, cursorPosition);
            }
        }
    }

    //the box around a line, used for the mouse and to place the heart
    private Rectangle GetBounds(int index)
    {
        Vector2 textSize = TextCreator.MeasureMenuText(_items[index].Text);
        int width = (int)textSize.X + ClickPadding * 2;

        return new Rectangle(_centerX - width / 2, _top + index * Spacing, width, ItemHeight);
    }
}
