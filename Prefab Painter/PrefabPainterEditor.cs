#if FLAX_EDITOR
using FlaxEditor.CustomEditors;
using FlaxEditor.CustomEditors.Editors;
using FlaxEditor.CustomEditors.Elements;
using FlaxEngine;
using FlaxEngine.GUI;

namespace PrefabPainter
{
    [CustomEditor(typeof(PrefabPainter))]
    public class PrefabPainterEditor : GenericEditor
    {
        private bool isPainting = false;
        private bool continuousPaint = false;
        private bool followSurfaceNormal = false;
        private ButtonElement paintButton;
        private CheckBoxElement continuousPaintToggle;
        private CheckBoxElement followSurfaceNormalToggle;
        private Color buttonColor = Color.Green;
        private string paintButtonText;
        public override void Initialize(LayoutElementsContainer layout)
        {
            isPainting = (Values[0] as PrefabPainter).paintToggle;
            continuousPaint = (Values[0] as PrefabPainter).continuousPaint;
            followSurfaceNormal = (Values[0] as PrefabPainter).followSurfaceNormal;

            layout.Label("Simple Prefab Painter", TextAlignment.Center);
            
            //Interactables
            paintButton = layout.Button("Start Painting", buttonColor, "Toggles painting");
            continuousPaintToggle = layout.Checkbox("Continuous Paint", "Enables click-and-drag painting");
            followSurfaceNormalToggle = layout.Checkbox("Follow Surface Normal", "Align spawned prefab to surface normal");
            
            //Setting up state of paintButton
            PaintButtonVisuals();

            //Setting up state of continuousPaintToggle
            if(!continuousPaint)
                continuousPaintToggle.CheckBox.State = CheckBoxState.Default;
            if(continuousPaint)
                continuousPaintToggle.CheckBox.State = CheckBoxState.Checked;

            //Setting up state of followSlopeToggle
            if(!followSurfaceNormal)
                followSurfaceNormalToggle.CheckBox.State = CheckBoxState.Default;
            if(followSurfaceNormal)
                followSurfaceNormalToggle.CheckBox.State = CheckBoxState.Checked;
            
            layout.Space(20);

            var group = layout.Group("Prefab List and Settings");
            base.Initialize(group);

            paintButton.Button.Clicked += ButtonClicked;
            continuousPaintToggle.CheckBox.StateChanged += ContinuousPaintChanged;
            followSurfaceNormalToggle.CheckBox.StateChanged += FollowSlopeChanged;
        }

        private void ButtonClicked()
        {
            //Bool switch
            isPainting = !isPainting;
            (Values[0] as PrefabPainter).paintToggle = isPainting;
            PaintButtonVisuals();
        }

        private void PaintButtonVisuals()
        {
            if(!isPainting)
            {
                paintButtonText = "Start Painting";
                buttonColor = Color.Green;
            }
            if(isPainting)
            {
                paintButtonText = "Painting";
                buttonColor = Color.Red;
            }
            paintButton.Button.SetColors(buttonColor);
            paintButton.Button.Text = paintButtonText;
        }

        private void ContinuousPaintChanged(CheckBox checkBox)
        {
            //continuousPaintToggle states, might do some other funky stuff later
            if(checkBox.State == CheckBoxState.Default)
            {
                continuousPaint = false;
            }
            if(checkBox.State == CheckBoxState.Checked)
            {
                continuousPaint = true;
            }
            (Values[0] as PrefabPainter).continuousPaint = continuousPaint;
        }

        private void FollowSlopeChanged(CheckBox checkBox)
        {
            //followSlopeToggle states, might do some other funky stuff later
            if(checkBox.State == CheckBoxState.Default)
            {
                followSurfaceNormal = false;
            }
            if(checkBox.State == CheckBoxState.Checked)
            {
                followSurfaceNormal = true;
            }
            (Values[0] as PrefabPainter).followSurfaceNormal = followSurfaceNormal;
        }
    }
}
#endif